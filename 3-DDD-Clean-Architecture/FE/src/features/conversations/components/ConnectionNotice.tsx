import { Spinner } from '@/components/ui/spinner';
import useConnectionStore from '@/features/conversations/stores/connectionStore';

/** 실시간 연결이 끊겼을 때만 보인다 */
const ConnectionNotice = () => {
	const isLost = useConnectionStore(state => state.isConnected === false);
	if (!isLost) return null;

	return (
		<p
			role='status'
			className='bg-muted text-muted-foreground flex items-center justify-center gap-2 py-1.5 text-sm'
		>
			<Spinner className='size-3.5' />
			연결이 끊겨 다시 연결하는 중입니다
		</p>
	);
};

export default ConnectionNotice;
