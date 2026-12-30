import { setupServer } from 'msw/node';

/** 테스트마다 server.use(...) 로 응답을 정한다. 정하지 않은 요청은 실패한다 */
const server = setupServer();

export default server;
