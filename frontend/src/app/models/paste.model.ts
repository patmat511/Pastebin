export interface Paste {
  code: string;
  content: string;
  language: string;
  viewCount: number;
  expiresAt: string | null;
  createdAt: string;
}

export interface CreatePasteRequest {
  content: string;
  language: string;
  expiresIn: ExpiresIn;
}

export type ExpiresIn = '1h' | '1d' | '7d' | 'never';

export interface ExpirationOption {
  value: ExpiresIn;
  label: string;
}

export const EXPIRATION_OPTIONS: ExpirationOption[] = [
  { value: '1h', label: '1 hour' },
  { value: '1d', label: '1 day' },
  { value: '7d', label: '7 days' },
  { value: 'never', label: 'Never' }
];