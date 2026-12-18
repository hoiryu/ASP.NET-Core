import { Toaster } from '@/components/ui/sonner';
import { TooltipProvider } from '@/components/ui/tooltip';
import { ENV_DEVTOOLS } from '@/config/env';
import session from '@/features/auth/session';
import '@/index.css';
import { httpClient } from '@/lib/network/httpClient';
import { signalRClient } from '@/lib/network/signalRClient';
import queryClient from '@/lib/queryClient';
import router from '@/router';
import { QueryClientProvider } from '@tanstack/react-query';
import { ReactQueryDevtools } from '@tanstack/react-query-devtools';
import { RouterProvider } from '@tanstack/react-router';
import { TanStackRouterDevtools } from '@tanstack/react-router-devtools';
import { ThemeProvider } from 'next-themes';
import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';

// lib 는 features 를 모르므로 여기서 이어 준다
httpClient.loadAuth(session);
signalRClient.loadAuth(session);

createRoot(document.getElementById('root')!).render(
	<StrictMode>
		<ThemeProvider attribute='class' storageKey='chat:theme' disableTransitionOnChange>
			<QueryClientProvider client={queryClient}>
				<TooltipProvider>
					<RouterProvider router={router} />
				</TooltipProvider>
				<Toaster position='top-center' />
				{/* 버튼이 메뉴와 입력란을 가려 필요할 때만 켠다 */}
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
