import type { QueryClient } from '@tanstack/react-query';
import { createRootRouteWithContext } from '@tanstack/react-router';

interface IRouterContext {
	queryClient: QueryClient;
}

export const Route = createRootRouteWithContext<IRouterContext>()({});
