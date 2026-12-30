import ApiError from '@/network/apiError';
import type { FieldValues, Path, UseFormSetError } from 'react-hook-form';

/** 서버 오류를 폼에 표시한다. 폼에 있는 필드는 그 필드에, 나머지는 root 에 */
export const applyApiError = <T extends FieldValues>(
	error: unknown,
	setError: UseFormSetError<T>,
	fields: readonly Path<T>[],
) => {
	const fieldErrors = error instanceof ApiError ? error.fieldErrors : {};
	const matched = fields.filter(field => fieldErrors[field]);

	for (const field of matched) setError(field, { message: fieldErrors[field] });

	if (matched.length === 0)
		setError('root', {
			message: error instanceof Error ? error.message : '요청을 처리하지 못했습니다',
		});
};
