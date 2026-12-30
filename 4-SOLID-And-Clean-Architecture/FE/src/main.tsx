import { Toaster } from '@/components/ui/Sonner';
import { ENV_DEVTOOLS } from '@/constants/env';
import '@/index.css';
import { httpClient } from '@/network/httpClient';
import queryClient from '@/network/queryClient';
import router from '@/router';
import { sessionService } from '@/services/sessionService';
import { QueryClientProvider } from '@tanstack/react-query';
import { ReactQueryDevtools } from '@tanstack/react-query-devtools';
import { RouterProvider } from '@tanstack/react-router';
import { TanStackRouterDevtools } from '@tanstack/react-router-devtools';
import { ThemeProvider } from 'next-themes';
import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';

// network 는 services 를 모르므로 여기서 이어 준다
httpClient.loadAuth(sessionService);

createRoot(document.getElementById('root')!).render(
	<StrictMode>
		<ThemeProvider attribute='class' storageKey='appcore:theme' disableTransitionOnChange>
			<QueryClientProvider client={queryClient}>
				<RouterProvider router={router} />
				<Toaster position='top-center' />
				{/* 버튼이 화면을 가려 필요할 때만 켠다 */}
				{ENV_DEVTOOLS && (
					<>
						<ReactQueryDevtools buttonPosition='bottom-right' />
						<TanStackRouterDevtools router={router} position='bottom-left' />
					</>
				)}
			</QueryClientProvider>
		</ThemeProvider>
	</StrictMode>,
);
