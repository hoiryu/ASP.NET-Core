import { useSyncExternalStore } from 'react';

const subscribe = (onChange: () => void) => {
	window.addEventListener('focus', onChange);
	window.addEventListener('blur', onChange);
	document.addEventListener('visibilitychange', onChange);

	return () => {
		window.removeEventListener('focus', onChange);
		window.removeEventListener('blur', onChange);
		document.removeEventListener('visibilitychange', onChange);
	};
};

const getSnapshot = () => document.visibilityState === 'visible' && document.hasFocus();

/** 사용자가 이 창을 보고 있는지 */
const useWindowActive = () => useSyncExternalStore(subscribe, getSnapshot);

export default useWindowActive;
