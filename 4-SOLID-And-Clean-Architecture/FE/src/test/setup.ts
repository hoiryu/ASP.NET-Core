import queryClient from '@/network/queryClient';
import server from '@/test/server';
import '@testing-library/jest-dom/vitest';
import { cleanup } from '@testing-library/react';
import { afterAll, afterEach, beforeAll } from 'vitest';

beforeAll(() => server.listen({ onUnhandledFrame: 'error' }));
afterEach(() => {
	cleanup();
	server.resetHandlers();
	queryClient.clear();
	localStorage.clear();
});
afterAll(() => server.close());
