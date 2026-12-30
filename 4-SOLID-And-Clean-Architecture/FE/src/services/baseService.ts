import type BaseRepository from '@/repositories/baseRepository';
import type { IListRequest } from '@/types/api';
import {
	keepPreviousData,
	mutationOptions,
	queryOptions,
	type QueryClient,
} from '@tanstack/react-query';

/** 훅은 부르지 않고 옵션만 돌려준다. 컴포넌트가 useQuery·useMutation 에 넘긴다 */
export default abstract class BaseService<T, TUpdate> {
	constructor(
		protected readonly key: string,
		private readonly repository: BaseRepository<T, TUpdate>,
	) {}

	public listOptions = (request: IListRequest) =>
		queryOptions({
			queryKey: [this.key, 'list', request],
			queryFn: ({ signal }) => this.repository.getList(request, signal),
			placeholderData: keepPreviousData,
		});

	/** 오류는 폼이 표시한다 */
	public updateOptions = () =>
		mutationOptions({
			mutationFn: ({ id, data }: { id: string; data: TUpdate }) =>
				this.repository.patch(id, data),
			onSuccess: (_data, _variables, _result, { client }) => this.invalidate(client),
			meta: { silent: true },
		});

	public deleteOptions = () =>
		mutationOptions({
			mutationFn: (id: string) => this.repository.delete(id),
			onSuccess: (_data, _variables, _result, { client }) => this.invalidate(client),
		});

	/** 이 Service 의 캐시 전체를 다시 조회한다 */
	protected invalidate = (client: QueryClient) =>
		client.invalidateQueries({ queryKey: [this.key] });
}
