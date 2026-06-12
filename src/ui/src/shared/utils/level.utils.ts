export type Level = 'Junior' | 'Middle' | 'Senior' | 'Expert';

const ORDER: Level[] = ['Junior', 'Middle', 'Senior', 'Expert'];

export function levels(): Level[] {
  return [...ORDER];
}

export function compare(a: Level, b: Level): number {
  return ORDER.indexOf(a) - ORDER.indexOf(b);
}

export function toLabel(level: Level): string {
  return level;
}

export function fromString(raw: string): Level | null {
  const match = ORDER.find(l => l.toLowerCase() === raw.toLowerCase());
  return match ?? null;
}
