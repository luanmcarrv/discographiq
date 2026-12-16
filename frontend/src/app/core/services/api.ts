import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface ApiInfo {
  name: string;
  version: string;
  status: string;
  description: string;
}

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private readonly http = inject(HttpClient);

  getInfo(): Observable<ApiInfo> {
    return this.http.get<ApiInfo>('/api/info');
  }
}
