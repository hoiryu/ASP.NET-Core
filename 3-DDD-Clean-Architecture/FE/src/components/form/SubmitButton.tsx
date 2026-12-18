import { Button } from '@/components/ui/button';
import { Spinner } from '@/components/ui/spinner';
import type { ReactNode } from 'react';

interface IProps {
	isPending: boolean;
	disabled?: boolean;
	children: ReactNode;
}

const SubmitButton = ({ isPending, disabled, children }: IProps) => (
	<Button type='submit' disabled={isPending || disabled}>
		{isPending && <Spinner />}
		{children}
	</Button>
);

export default SubmitButton;
