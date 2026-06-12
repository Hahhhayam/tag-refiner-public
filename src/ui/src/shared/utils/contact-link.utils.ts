export type ContactLinkKind = 'Email' | 'LinkedIn' | 'GitHub' | 'Telegram' | 'Website' | 'Other';

const ICONS: Record<ContactLinkKind, string> = {
  Email: 'email',
  LinkedIn: 'work',
  GitHub: 'code',
  Telegram: 'send',
  Website: 'language',
  Other: 'link',
};

export function iconFor(kind: ContactLinkKind): string {
  return ICONS[kind];
}

export function allKinds(): ContactLinkKind[] {
  return Object.keys(ICONS) as ContactLinkKind[];
}
