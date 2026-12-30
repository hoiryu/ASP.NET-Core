export const ENV_API_BASE_URL: string = import.meta.env.VITE_API_BASE_URL ?? ''; // BE 주소 (기본 = FE 와 같은 주소)
export const ENV_DEVTOOLS = import.meta.env.DEV && import.meta.env.VITE_DEVTOOLS === 'true'; // TanStack devtools 표시
