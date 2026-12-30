import ApiError from '@/network/apiError';
import { MutationCache, QueryCache, QueryClient } from '@tanstack/react-query';
import { toast } from 'sonner';

declare module '@tanstack/react-query' {
	interface Register {
		queryMeta: { silent?: boolean };
		mutationMeta: { silent?: boolean };
	}
}

// 오류 안내는 여기 한 곳에서 한다. 화면이 직접 보여주면 meta: { silent: true } 를 준다
const notifyError = (error: Error, silent?: boolean) => {
	if (silent) return;
	// 세션이 끝난 경우의 안내는 session.endSession 이 한다
	if (error instanceof ApiError && error.status === 401) return;

	toast.error(error.message, { id: error.message });
};

const queryClient = new QueryClient({
	queryCache: new QueryCache({
		onError: (error, query) => notifyError(error, query.meta?.silent),
	}),
	mutationCache: new MutationCache({
		onError: (error, _variables, _result, mutation) =>
			notifyError(error, mutation.meta?.silent),
	}),
	defaultOptions: {
		queries: {
			staleTime: 30_000,
			refetchOnWindowFocus: false,
			// 4xx 는 다시 보내도 같으므로 연결 실패·5xx 만 재시도한다
			retry: (count, error) =>
				count < 2 &&
				!(error instanceof ApiError && error.status >= 400 && error.status < 500),
		},
	},
});

export default queryClient;
