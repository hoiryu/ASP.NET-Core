import type { IAuthTokens } from '@/features/auth/types';
import { create } from 'zustand';
import { createJSONStorage, persist } from 'zustand/middleware';

const TOKEN_STORAGE_KEY = 'chat:token-store';

interface ITokenStore {
	tokens: IAuthTokens | null;
	setTokens: (tokens: IAuthTokens | null) => void;
}

const useTokenStore = create<ITokenStore>()(
	persist(
		set => ({
			tokens: null,
			setTokens: tokens => set({ tokens }),
		}),
		{ name: TOKEN_STORAGE_KEY, storage: createJSONStorage(() => localStorage) },
	),
);

// 다른 탭의 토큰 갱신·로그아웃을 따라간다. 다른 탭에서 다시 로그인했으면 이전 사용자의 화면이 남지 않게 새로 연다
window.addEventListener('storage', ({ key }) => {
	if (key !== TOKEN_STORAGE_KEY) return;

	const before = useTokenStore.getState().tokens?.sessionId;
	void Promise.resolve(useTokenStore.persist.rehydrate()).then(() => {
		const after = useTokenStore.getState().tokens?.sessionId;
		if (after && before !== after) window.location.reload();
	});
});

export default useTokenStore;
