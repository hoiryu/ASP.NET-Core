import babel from '@rolldown/plugin-babel';
import tailwindcss from '@tailwindcss/vite';
import { tanstackRouter } from '@tanstack/router-plugin/vite';
import react, { reactCompilerPreset } from '@vitejs/plugin-react';
import { fileURLToPath } from 'node:url';
import { loadEnv } from 'vite';
import { defineConfig } from 'vitest/config';

export default defineConfig(({ mode }) => {
	const env = loadEnv(mode, process.cwd(), '');
	const proxyTarget = env.VITE_API_PROXY_TARGET || 'http://localhost:4000';

	return {
		plugins: [
			// react() 보다 먼저 와야 한다
			tanstackRouter({ autoCodeSplitting: true, quoteStyle: 'single', semicolons: true }),
			react(),
			babel({
				presets: [reactCompilerPreset()],
				exclude: [/[/\\]node_modules[/\\]/, /routeTree\.gen\.ts$/],
			}),
			tailwindcss(),
		],
		resolve: {
			alias: { '@': fileURLToPath(new URL('./src', import.meta.url)) },
		},
		optimizeDeps: {
			// 코드 스플릿된 페이지의 의존성은 기본 스캐너가 찾지 못해 첫 방문 때 전체 새로고침이 일어난다
			entries: ['index.html', 'src/routes/**/*.tsx'],
		},
		server: {
			port: Number(env.VITE_DEV_PORT) || 5173,
			// BE 에 CORS 설정이 없으므로 같은 주소로 보이게 넘긴다
			proxy: {
				'/api': proxyTarget,
				'/hubs': { target: proxyTarget, ws: true },
			},
			// 브라우저 콘솔 오류를 개발 서버 터미널에도 출력한다
			forwardConsole: true,
		},
		test: {
			environment: 'jsdom',
			// Node 의 fetch 는 상대 주소를 받지 않는다
			env: { VITE_API_BASE_URL: 'http://localhost:3000' },
			setupFiles: ['./src/test/setup.ts'],
			include: ['src/**/*.test.{ts,tsx}'],
		},
	};
});
