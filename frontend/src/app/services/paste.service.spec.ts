import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { PasteService } from './paste.service';
import { CreatePasteRequest, Paste } from '../models/paste.model';

describe('PasteService', () => {
  let service: PasteService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        PasteService,
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(PasteService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should POST to /api/pastes when creating', () => {
    const request: CreatePasteRequest = {
      content: 'hello',
      language: 'csharp',
      expiresIn: '1h'
    };

    const expectedResponse: Paste = {
      code: 'eeee1',
      content: 'hello',
      language: 'csharp',
      viewCount: 0,
      expiresAt: '2026-05-01T13:00:00Z',
      createdAt: '2026-05-01T12:00:00Z'
    };

    service.create(request).subscribe((paste) => {
      expect(paste).toEqual(expectedResponse);
    });

    const req = httpMock.expectOne('/api/pastes');
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(request);
    req.flush(expectedResponse);
  });

  it('should GET /api/pastes/:code when fetching by code', () => {
    const code = 'eeee1';

    service.getByCode(code).subscribe();

    const req = httpMock.expectOne(`/api/pastes/${code}`);
    expect(req.request.method).toBe('GET');
    req.flush({});
  });

  it('should DELETE /api/pastes/:code', () => {
    const code = 'eeee1';

    service.delete(code).subscribe();

    const req = httpMock.expectOne(`/api/pastes/${code}`);
    expect(req.request.method).toBe('DELETE');
    req.flush(null);
  });
});