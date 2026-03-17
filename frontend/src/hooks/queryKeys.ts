export const dreamKeys = {
  all: ['dreams'] as const,
  detail: (id: string) => ['dreams', id] as const,
}
