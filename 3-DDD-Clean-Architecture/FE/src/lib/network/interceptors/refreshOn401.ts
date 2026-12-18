import { getBearer, setBearer } from '@/lib/network/bearer';
import type { TGetAuth } from '@/lib/network/sessionAuth';
import ky, { type AfterResponseHook } from 'ky';

/** 401 이면 토큰을 갱신해 한 번 다시 보낸다 */
export const refreshOn401 =
	(getAuth: TGetAuth): AfterResponseHook =>
	async ({ request, response, retryCount }) => {
		if (response.status !== 401) return;

		// 새 토큰도 거절됐다 (탈퇴한 계정 등)
		if (retryCount > 0) {
			getAuth()?.endSession();
			return;
		}

		const token = await getAuth()?.getAccessToken(getBearer(request.headers));
		if (!token) return;

		const headers = new Headers(request.headers);
		setBearer(headers, token);

		return ky.retry({ request: new Request(request, { headers }), delay: 0 });
	};
