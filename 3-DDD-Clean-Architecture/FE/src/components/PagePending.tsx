import { Spinner } from '@/components/ui/spinner';

const PagePending = () => (
	<div className='flex size-full min-h-40 items-center justify-center'>
		<Spinner aria-label='불러오는 중' className='text-muted-foreground size-6' />
	</div>
);

export default PagePending;
