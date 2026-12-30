import { httpClient } from '@/network/httpClient';
import type { IListRequest, IPagedResponse } from '@/types/api';

/** 목록 조회와 한 건 수정·삭제. BE 는 수정·삭제 대상을 filter 로 고른다 */
export default abstract class BaseRepository<T, TUpdate> {
	constructor(protected readonly path: string) {}

	public getList = (request: IListRequest, signal?: AbortSignal) =>
		httpClient.get<IPagedResponse<T>>(this.path, { searchParams: { ...request }, signal });

	/** 반환 = 바뀐 행 수 */
	public patch = (id: string, data: TUpdate) =>
		httpClient.patch<number>(this.path, data, { searchParams: { filter: `id=${id}` } });

	/** 반환 = 지운 행 수 */
	public delete = (id: string) =>
		httpClient.delete<number>(this.path, { searchParams: { filter: `id=${id}` } });
}
