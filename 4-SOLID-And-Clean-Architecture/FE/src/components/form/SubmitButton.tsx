import { Button } from '@/components/ui/Button';
import { Spinner } from '@/components/ui/Spinner';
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
