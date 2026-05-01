import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CreatePasteRequest, Paste } from '../models/paste.model';

@Injectable({ providedIn: 'root' })
export class PasteService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/pastes';

  create(request: CreatePasteRequest): Observable<Paste> {
    return this.http.post<Paste>(this.baseUrl, request);
  }

  getByCode(code: string): Observable<Paste> {
    return this.http.get<Paste>(`${this.baseUrl}/${code}`);
  }

  delete(code: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${code}`);
  }
}