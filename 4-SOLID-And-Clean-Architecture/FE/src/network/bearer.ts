const BEARER = 'Bearer ';

export const setBearer = (headers: Headers, token: string) =>
	headers.set('Authorization', BEARER + token);

export const getBearer = (headers: Headers) => headers.get('Authorization')?.slice(BEARER.length);
