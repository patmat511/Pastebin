import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { PasteService } from '../../services/paste.service';
import { CreatePasteRequest, EXPIRATION_OPTIONS, ExpiresIn } from '../../models/paste.model';

@Component({
  selector: 'app-create',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './create.component.html',
  styleUrl: './create.component.css'
})
export class CreateComponent {
  private readonly pasteService = inject(PasteService);
  private readonly router = inject(Router);

  readonly expirationOptions = EXPIRATION_OPTIONS;

  content = '';
  language = 'plaintext';
  expiresIn: ExpiresIn = 'never';

  readonly isSubmitting = signal(false);
  readonly errorMessage = signal<string | null>(null);

  submit(): void {
    if (this.content.trim().length === 0) {
      this.errorMessage.set('Content cannot be empty.');
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const request: CreatePasteRequest = {
      content: this.content,
      language: this.language,
      expiresIn: this.expiresIn
    };

    this.pasteService.create(request).subscribe({
      next: (paste) => {
        this.router.navigate(['/p', paste.code]);
      },
      error: (err) => {
        this.isSubmitting.set(false);
        this.errorMessage.set('Failed to create paste. Please try again.');
        console.error('Create paste error:', err);
      }
    });
  }
}