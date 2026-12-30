import ErrorFallback from '@/components/ErrorFallback';
import NotFound from '@/components/NotFound';
import PagePending from '@/components/PagePending';
import queryClient from '@/network/queryClient';
import { routeTree } from '@/routeTree.gen';
import { createRouter } from '@tanstack/react-router';

const router = createRouter({
	routeTree,
	context: { queryClient },
	defaultPreload: 'intent',
	// 캐시의 신선도는 TanStack Query 가 정한다
	defaultPreloadStaleTime: 0,
	defaultPendingMs: 300,
	defaultPendingComponent: PagePending,
	defaultErrorComponent: ErrorFallback,
	defaultNotFoundComponent: NotFound,
});

declare module '@tanstack/react-router' {
	interface Register {
		router: typeof router;
	}
}

export default router;
