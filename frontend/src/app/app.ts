import { Component, inject, signal } from '@angular/core';
import { ApiService, ApiInfo } from './core/services/api';

@Component({
  selector: 'app-root',
  imports: [],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  private readonly apiService = inject(ApiService);

  protected readonly apiInfo = signal<ApiInfo | null>(null);
  protected readonly error = signal<string | null>(null);

  constructor() {
    this.apiService.getInfo().subscribe({
      next: (response) => {
        this.apiInfo.set(response);
      },
      error: () => {
        this.error.set('Não foi possível conectar à API.');
      }
    });
  }
}
