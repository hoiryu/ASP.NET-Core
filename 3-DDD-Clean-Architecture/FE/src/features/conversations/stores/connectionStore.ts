import { create } from 'zustand';

interface IConnectionStore {
	/** null = 아직 한 번도 연결하지 않음 */
	isConnected: boolean | null;
	setConnected: (isConnected: boolean | null) => void;
}

const useConnectionStore = create<IConnectionStore>()(set => ({
	isConnected: null,
	setConnected: isConnected => set({ isConnected }),
}));

export default useConnectionStore;
