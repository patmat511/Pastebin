import { Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { DatePipe } from '@angular/common';
import { Observable, of, switchMap, map, catchError } from 'rxjs';
import { PasteService } from '../../services/paste.service';
import { Paste } from '../../models/paste.model';

type ViewState =
  | { status: 'loading' }
  | { status: 'loaded'; paste: Paste }
  | { status: 'not-found' }
  | { status: 'error'; message: string };

@Component({
  selector: 'app-view',
  standalone: true,
  imports: [RouterLink, DatePipe],
  templateUrl: './view.component.html',
  styleUrl: './view.component.css'
})
export class ViewComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly pasteService = inject(PasteService);

readonly state = toSignal(
  this.route.paramMap.pipe(
    switchMap((params) => {
      const code = params.get('code') ?? '';
      return this.loadPaste(code);
    })
  ),
  { initialValue: { status: 'loading' } as ViewState }
);

  readonly paste = computed(() => {
    const s = this.state();
    return s.status === 'loaded' ? s.paste : null;
  });

  readonly isDeleting = signal(false);

  rawUrl(code: string): string {
    return `/api/pastes/${code}`;
  }

  copyToClipboard(text: string): void {
    navigator.clipboard.writeText(text).catch((err) => {
      console.error('Clipboard write failed:', err);
    });
  }

  delete(code: string): void {
    if (!confirm('Delete this paste? This cannot be undone.')) {
      return;
    }

    this.isDeleting.set(true);
    this.pasteService.delete(code).subscribe({
      next: () => this.router.navigate(['/']),
      error: (err) => {
        this.isDeleting.set(false);
        console.error('Delete failed:', err);
        alert('Failed to delete paste.');
      }
    });
  }

  private loadPaste(code: string): Observable<ViewState> {
    return this.pasteService.getByCode(code).pipe(
      map((paste) => ({ status: 'loaded' as const, paste })),
      catchError((err) => {
        if (err.status === 404) {
          return of<ViewState>({ status: 'not-found' });
        }
        return of<ViewState>({ status: 'error', message: 'Failed to load paste.' });
      })
    );
  }
}