#!/usr/bin/env python3
"""Aggregate fresh Cobertura reports by source line and enforce per-file coverage."""

from __future__ import annotations

import argparse
import subprocess
import sys
import xml.etree.ElementTree as ET
from pathlib import Path


def git_files(root: Path, *args: str) -> list[str]:
    result = subprocess.run(
        ["git", "-C", str(root), *args], check=True, capture_output=True, text=True
    )
    return [line.strip().replace("\\", "/") for line in result.stdout.splitlines() if line.strip()]


def production_files(root: Path) -> list[str]:
    repository = Path(
        subprocess.run(
            ["git", "-C", str(root), "rev-parse", "--show-toplevel"],
            check=True,
            capture_output=True,
            text=True,
        ).stdout.strip()
    )
    prefix = root.relative_to(repository).as_posix()
    pathspec = "src"
    tracked = git_files(root, "diff", "--name-only", "--diff-filter=ACMRT", "HEAD", "--", pathspec)
    untracked = git_files(root, "ls-files", "--others", "--exclude-standard", "--", pathspec)
    result = set()
    for name in tracked + untracked:
        if prefix != "." and name.startswith(f"{prefix}/"):
            name = name[len(prefix) + 1 :]
        if name.endswith(".cs") and "/obj/" not in name and "/bin/" not in name:
            result.add(name)
    return sorted(result)


def map_filename(root: Path, source_roots: list[Path], filename: str, expected: set[str]) -> str | None:
    path = Path(filename)
    candidates = [path] if path.is_absolute() else [root / path]
    candidates.extend(source / filename for source in source_roots)
    for candidate in candidates:
        try:
            relative = candidate.resolve().relative_to(root.resolve()).as_posix()
        except (OSError, ValueError):
            continue
        if relative in expected:
            return relative
    normalized = filename.replace("\\", "/").lstrip("./")
    matches = [name for name in expected if normalized.endswith(name)]
    return matches[0] if len(matches) == 1 else None


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--repo-root", type=Path, default=Path.cwd())
    parser.add_argument("--report-root", type=Path, required=True)
    parser.add_argument("--threshold", type=float, default=80.0)
    parser.add_argument("--suites", nargs="+", default=["domain", "application", "integration"])
    args = parser.parse_args()
    root = args.repo_root.resolve()
    report_root = (root / args.report_root).resolve()
    expected = set(production_files(root))
    if not expected:
        print("ERRO: nenhum arquivo de produção novo/alterado foi encontrado em src/.")
        return 2

    reports: list[Path] = []
    for suite in args.suites:
        suite_reports = sorted((report_root / suite).glob("**/coverage.cobertura.xml"))
        if not suite_reports:
            print(f"ERRO: nenhum relatório Cobertura novo para a suite '{suite}'.")
            return 2
        reports.extend(suite_reports)

    source_roots: list[Path] = []
    coverage: dict[str, dict[int, bool]] = {}
    for report in reports:
        tree = ET.parse(report)
        sources = tree.getroot().findall("./sources/source")
        source_roots.extend(Path(source.text or ".") for source in sources)
        for cls in tree.findall(".//class"):
            filename = cls.attrib.get("filename", "")
            mapped = map_filename(root, source_roots, filename, expected)
            if mapped is None:
                continue
            lines = coverage.setdefault(mapped, {})
            for line in cls.findall("./lines/line"):
                number = int(line.attrib["number"])
                lines[number] = lines.get(number, False) or int(line.attrib.get("hits", "0")) > 0

    missing = sorted(expected - coverage.keys())
    if missing:
        print("ERRO: arquivos de produção sem entrada de cobertura:")
        print("\n".join(f"  {name}" for name in missing))
        return 2

    failed = False
    valid_lines = sum(len(lines) for lines in coverage.values())
    covered_lines = sum(sum(lines.values()) for lines in coverage.values())
    rate = covered_lines / valid_lines if valid_lines else 0.0
    cobertura = ET.Element(
        "coverage",
        {
            "line-rate": f"{rate:.6f}",
            "branch-rate": "0",
            "lines-covered": str(covered_lines),
            "lines-valid": str(valid_lines),
            "branches-covered": "0",
            "branches-valid": "0",
            "complexity": "0",
            "version": "1.9",
            "timestamp": "0",
        },
    )
    ET.SubElement(cobertura, "sources").append(ET.Element("source"))
    cobertura.find("./sources/source").text = str(root)
    packages = ET.SubElement(cobertura, "packages")
    package = ET.SubElement(
        packages,
        "package",
        {"name": "DiscographIQ.Feature", "line-rate": f"{rate:.6f}", "branch-rate": "0", "complexity": "0"},
    )
    classes = ET.SubElement(package, "classes")
    for name, lines in sorted(coverage.items()):
        line_total = len(lines)
        line_covered = sum(lines.values())
        klass = ET.SubElement(
            classes,
            "class",
            {
                "name": name.replace("/", ".").removesuffix(".cs"),
                "filename": name,
                "line-rate": f"{line_covered / line_total if line_total else 0.0:.6f}",
                "branch-rate": "0",
                "complexity": "0",
            },
        )
        ET.SubElement(klass, "methods")
        class_lines = ET.SubElement(klass, "lines")
        for number, hit in sorted(lines.items()):
            ET.SubElement(class_lines, "line", {"number": str(number), "hits": "1" if hit else "0", "branch": "false"})
    aggregate_path = report_root / "coverage-merged.cobertura.xml"
    aggregate_path.parent.mkdir(parents=True, exist_ok=True)
    ET.ElementTree(cobertura).write(aggregate_path, encoding="utf-8", xml_declaration=True)

    print(f"Relatórios novos agregados: {len(reports)}; arquivos de produção: {len(expected)}")
    print(f"Relatório agregado deduplicado: {aggregate_path.relative_to(root)}")
    for name in sorted(expected):
        lines = coverage[name]
        total = len(lines)
        covered = sum(lines.values())
        percentage = 100.0 if total == 0 else covered * 100.0 / total
        print(f"{percentage:6.2f}% ({covered}/{total}) {name}")
        if total == 0 or percentage < args.threshold:
            failed = True
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main())
