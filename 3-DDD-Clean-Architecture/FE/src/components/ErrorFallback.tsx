import { Button } from '@/components/ui/button';
import {
	Empty,
	EmptyContent,
	EmptyDescription,
	EmptyHeader,
	EmptyMedia,
	EmptyTitle,
} from '@/components/ui/empty';
import { useQueryErrorResetBoundary } from '@tanstack/react-query';
import { useRouter, type ErrorComponentProps } from '@tanstack/react-router';
import { TriangleAlertIcon } from 'lucide-react';
import { useEffect } from 'react';

/** 라우트의 loader·렌더 오류 화면 */
const ErrorFallback = ({ error }: ErrorComponentProps) => {
	const router = useRouter();
	const { reset } = useQueryErrorResetBoundary();

	useEffect(() => reset(), [reset]);

	return (
		<Empty>
			<EmptyHeader>
				<EmptyMedia variant='icon'>
					<TriangleAlertIcon />
				</EmptyMedia>
				<EmptyTitle>화면을 불러오지 못했습니다</EmptyTitle>
				<EmptyDescription>
					{error instanceof Error ? error.message : '알 수 없는 오류입니다'}
				</EmptyDescription>
			</EmptyHeader>
			<EmptyContent>
				{/* loader 를 다시 실행하고 오류 상태를 초기화한다 */}
				<Button onClick={() => void router.invalidate()}>다시 시도</Button>
			</EmptyContent>
		</Empty>
	);
};

export default ErrorFallback;
