import axios from 'axios'

export function getApiErrorCode(err: unknown): string {
  if (axios.isAxiosError(err)) {
    const code = (err.response?.data as { error_code?: string })?.error_code
    return code ?? 'UNKNOWN'
  }
  return 'UNKNOWN'
}
