export const dreamKeys = {
  all: ['dreams'] as const,
  detail: (id: string) => ['dreams', id] as const,
  public: (tag?: string) => ['dreams', 'public', tag ?? ''] as const,
  similar: (id: string) => ['dreams', 'similar', id] as const,
  insights: () => ['community', 'insights'] as const,
}

export const featureKeys = {
  all: ['features'] as const,
}
