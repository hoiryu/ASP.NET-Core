import type { IProblemDetails } from '@/types/api';

const toFallbackMessage = (status: number) => {
	if (status === 0) return '서버에 연결할 수 없습니다';
	if (status === 401) return '로그인이 필요합니다';
	if (status === 403) return '권한이 없습니다';
	if (status === 404) return '대상을 찾을 수 없습니다';
	if (status >= 500) return '서버 오류가 발생했습니다';

	return '요청을 처리하지 못했습니다';
};

/** HttpClient 가 던지는 유일한 오류. status 0 은 응답을 받지 못한 경우(연결 실패·시간 초과) */
export default class ApiError extends Error {
	public override readonly name = 'ApiError';

	constructor(
		public readonly status: number,
		message?: string,
		/** 필드명(camelCase) → 첫 메시지 */
		public readonly fieldErrors: Record<string, string> = {},
		options?: ErrorOptions,
	) {
		super(message || toFallbackMessage(status), options);
	}

	public static fromProblem(status: number, problem: unknown, cause?: unknown) {
		const { detail, errors } = (
			typeof problem === 'object' && problem !== null ? problem : {}
		) as IProblemDetails;

		const fieldErrors: Record<string, string> = {};
		for (const [property, messages] of Object.entries(errors ?? {})) {
			if (!messages[0]) continue;
			fieldErrors[property.charAt(0).toLowerCase() + property.slice(1)] = messages[0];
		}

		return new ApiError(
			status,
			Object.values(fieldErrors)[0] ?? detail,
			fieldErrors,
			cause === undefined ? undefined : { cause },
		);
	}
}
