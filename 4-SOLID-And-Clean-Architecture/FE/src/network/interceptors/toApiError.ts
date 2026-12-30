import ApiError from '@/network/apiError';
import { isHTTPError, type BeforeErrorHook } from 'ky';

/** 실패를 ApiError 로 통일한다. 서버에 닿지 못했으면 status 0 */
export const toApiError: BeforeErrorHook = ({ error }) => {
	if (error instanceof ApiError) return error;
	if (isHTTPError(error)) return ApiError.fromProblem(error.response.status, error.data, error);

	// 화면 이동 등으로 취소한 요청은 TanStack Query 가 알아보도록 그대로 둔다
	if (error.name === 'AbortError') return error;

	return new ApiError(0, undefined, undefined, { cause: error });
};
