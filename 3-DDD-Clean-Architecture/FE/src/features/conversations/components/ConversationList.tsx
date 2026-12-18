import { Button } from '@/components/ui/button';
import { Spinner } from '@/components/ui/spinner';
import { conversationListOptions } from '@/features/conversations/api/conversationQueries';
import ConversationListItem from '@/features/conversations/components/ConversationListItem';
import { useSuspenseInfiniteQuery } from '@tanstack/react-query';
import { useInView } from 'react-intersection-observer';

/** 내 대화방, 최근 활동순. 끝까지 내리면 다음 페이지를 받는다 */
const ConversationList = () => {
	const {
		data: conversations,
		hasNextPage,
		isFetchingNextPage,
		isFetchNextPageError,
		fetchNextPage,
	} = useSuspenseInfiniteQuery(conversationListOptions());

	const { ref } = useInView({
		skip: !hasNextPage || isFetchingNextPage || isFetchNextPageError,
		rootMargin: '200px',
		onChange: inView => inView && void fetchNextPage(),
	});

	if (conversations.length === 0)
		return (
			<p className='text-muted-foreground p-6 text-center text-sm'>
				아직 대화가 없습니다. 새 대화를 시작해 보세요
			</p>
		);

	return (
		<ul className='flex flex-col gap-0.5 p-2'>
			{conversations.map(conversation => (
				<li key={conversation.id}>
					<ConversationListItem conversation={conversation} />
				</li>
			))}
			{hasNextPage && (
				<li ref={ref} className='flex justify-center p-3'>
					{isFetchNextPageError ? (
						<Button variant='ghost' onClick={() => void fetchNextPage()}>
							더 불러오기
						</Button>
					) : (
						<Spinner />
					)}
				</li>
			)}
		</ul>
	);
};

export default ConversationList;
