# Regra de CancellationToken

- Em código assíncrono de I/O, aceite e propague `CancellationToken` ao longo do fluxo, quando a API chamada oferecer suporte.
- Não descarte silenciosamente um token recebido.
- Ao introduzir código que ainda não possua um padrão local, siga esta regra sem presumir bibliotecas adicionais.
