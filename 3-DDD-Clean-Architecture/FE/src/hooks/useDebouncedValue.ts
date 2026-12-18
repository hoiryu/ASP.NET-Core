import { useEffect, useState } from 'react';

/** 값이 delay 동안 바뀌지 않으면 그 값을 돌려준다 */
const useDebouncedValue = <T>(value: T, delay = 300): T => {
	const [debounced, setDebounced] = useState(value);

	useEffect(() => {
		const timer = setTimeout(() => setDebounced(value), delay);
		return () => clearTimeout(timer);
	}, [value, delay]);

	return debounced;
};

export default useDebouncedValue;
