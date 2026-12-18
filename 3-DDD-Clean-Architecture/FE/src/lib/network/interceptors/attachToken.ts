import ApiError from '@/lib/apiError';
import { setBearer } from '@/lib/network/bearer';
import type { TGetAuth } from '@/lib/network/sessionAuth';
import type { BeforeRequestHook } from 'ky';

/** 요청에 토큰을 붙인다. 토큰이 없으면 보내지 않는다 */
export const attachToken =
	(getAuth: TGetAuth): BeforeRequestHook =>
	async ({ request }) => {
		const token = await getAuth()?.getAccessToken();
		if (!token) throw new ApiError(401);

		setBearer(request.headers, token);
	};
