import { Button } from '@/components/ui/button';
import { Tooltip, TooltipContent, TooltipTrigger } from '@/components/ui/tooltip';
import session from '@/features/auth/session';
import { useMe } from '@/features/users/api/userQueries';
import { ROLE_ADMIN } from '@/features/users/consts';
import { Link, type LinkProps } from '@tanstack/react-router';
import {
	LogOutIcon,
	MessageCircleIcon,
	MoonIcon,
	SunIcon,
	UserIcon,
	UsersIcon,
	type LucideIcon,
} from 'lucide-react';
import { useTheme } from 'next-themes';
import type { ReactElement } from 'react';

const NAV_ITEMS: { to: LinkProps['to']; label: string; icon: LucideIcon; adminOnly?: boolean }[] = [
	{ to: '/chats', label: '대화', icon: MessageCircleIcon },
	{ to: '/profile', label: '내 프로필', icon: UserIcon },
	{ to: '/admin/users', label: '사용자 관리', icon: UsersIcon, adminOnly: true },
];

const WithTooltip = ({ label, children }: { label: string; children: ReactElement }) => (
	<Tooltip>
		<TooltipTrigger render={children} />
		<TooltipContent side='right'>{label}</TooltipContent>
	</Tooltip>
);

/** 넓은 화면은 왼쪽 세로, 좁은 화면은 아래쪽 가로 */
const AppNavigation = () => {
	const isAdmin = useMe().roles.includes(ROLE_ADMIN);
	const { resolvedTheme, setTheme } = useTheme();
	const isDark = resolvedTheme === 'dark';
	const themeLabel = isDark ? '밝은 화면으로' : '어두운 화면으로';

	return (
		<nav
			aria-label='주 메뉴'
			className='flex shrink-0 items-center justify-around gap-1 border-t p-2 md:flex-col md:justify-start md:border-t-0 md:border-r'
		>
			{NAV_ITEMS.filter(item => !item.adminOnly || isAdmin).map(
				({ to, label, icon: Icon }) => (
					<WithTooltip key={to} label={label}>
						<Link
							to={to}
							aria-label={label}
							className='text-muted-foreground hover:bg-accent data-[status=active]:bg-accent data-[status=active]:text-primary flex size-10 items-center justify-center rounded-lg'
						>
							<Icon className='size-5' />
						</Link>
					</WithTooltip>
				),
			)}
			<WithTooltip label={themeLabel}>
				<Button
					variant='ghost'
					className='text-muted-foreground size-10 md:mt-auto'
					aria-label={themeLabel}
					onClick={() => setTheme(isDark ? 'light' : 'dark')}
				>
					{isDark ? <SunIcon className='size-5' /> : <MoonIcon className='size-5' />}
				</Button>
			</WithTooltip>
			<WithTooltip label='로그아웃'>
				<Button
					variant='ghost'
					className='text-muted-foreground size-10'
					aria-label='로그아웃'
					onClick={session.logout}
				>
					<LogOutIcon className='size-5' />
				</Button>
			</WithTooltip>
		</nav>
	);
};

export default AppNavigation;
