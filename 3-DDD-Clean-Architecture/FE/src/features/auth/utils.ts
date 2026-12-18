import type { IAuthTokens } from '@/features/auth/types';

const REFRESH_MARGIN_MS = 60_000;

/** 만료 1분 전부터 true (유효 시간이 짧으면 절반이 지났을 때부터) */
export const shouldRefreshToken = (
	{ receivedAt, expiresIn }: Pick<IAuthTokens, 'receivedAt' | 'expiresIn'>,
	now = Date.now(),
) => {
	const lifetime = expiresIn * 1000;
	return now >= receivedAt + lifetime - Math.min(REFRESH_MARGIN_MS, lifetime / 2);
};
