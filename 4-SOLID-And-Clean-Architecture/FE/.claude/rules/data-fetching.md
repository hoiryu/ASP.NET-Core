# 서버 데이터

`컴포넌트 → useQuery(xxxService.xxxOptions()) → XxxRepository → httpClient(ky) → BE`

## 요청 (`network/httpClient.ts`)

- 요청은 Repository 가 `httpClient` 로만 보낸다. 토큰 첨부, 만료 전 갱신, 401 이면 갱신 후 한 번 재시도, `ApiError` 변환을 맡는다.
- 요청·응답 공통 처리는 `network/interceptors/` 에 한 파일에 하나씩 두고 `httpClient` 생성자에서 연결한다.
- 로그인·가입·토큰 갱신만 `httpClient.anonymous` 를 쓴다.
- 자동 재시도는 TanStack Query 에만 둔다. ky 에도 켜면 요청이 몇 배로 늘어난다.

## Repository

```ts
export default class UserRepository extends BaseRepository<IUser, TUpdateUserRequest> {
	constructor() {
		super('users');
	}

	public getMe = (signal?: AbortSignal) => httpClient.get<IUser>(`${this.path}/me`, { signal });
}

export const userRepository = new UserRepository();
```

- `BaseRepository<T, TUpdate>`: `getList`, `patch`, `delete`. BE 의 수정·삭제는 `filter=id=<guid>` 로 대상을 고르므로 그 변환도 여기서 한다.

## Service

```ts
export default class UserService extends BaseService<IUser, TUpdateUserRequest> {
	constructor(private readonly userRepository: UserRepository) {
		super('users', userRepository);
	}

	public meOptions = () =>
		queryOptions({
			queryKey: [this.key, 'me'],
			queryFn: ({ signal }) => this.userRepository.getMe(signal),
		});
}

export const userService = new UserService(userRepository);
```

- `BaseService<T, TUpdate>`: `listOptions`, `updateOptions`, `deleteOptions`.
- **Service 안에서 훅(`useXxx`)을 부르지 않는다.** 클래스 안의 훅은 `rules-of-hooks` 오류이고, 이 규칙은 끄지 않는다. 옵션만 돌려주고 훅은 컴포넌트가 부른다.

```tsx
const { data } = useQuery(userService.listOptions(request));
const updateUser = useMutation(userService.updateOptions());
```

- 여러 화면이 같은 호출을 반복하면 `features/<기능>/hooks/useXxx.ts` 에 일반 훅으로 만든다.
- `queryFn` 의 `signal` 은 ky 까지 넘긴다.
- loader 는 같은 옵션으로 `queryClient.query({ ...options, staleTime: 'static' })` 를 쓴다 (`ensureQueryData`, `prefetchQuery` 는 deprecated).

## 캐시 갱신

- queryKey 는 `[this.key, ...]` 로 시작한다. `this.key` 만으로 그 Service 의 캐시 전체를 무효화할 수 있다.
- 쓰기 후 갱신은 Service 의 `mutationOptions` `onSuccess` 에서 한다. 다른 Service 의 데이터까지 바뀌면 그 key 도 여기서 무효화한다.
- 화면 이동이나 창 닫기처럼 화면에 관한 일은 컴포넌트가 `mutate` 의 `onSuccess` 로 한다.
- 로그아웃하면 `(unauthenticated)/route.tsx` 가 캐시를 비운다. 사용자별 store 를 새로 만들면 여기서 함께 비운다.

## 오류

- 안내는 `network/queryClient.ts` 가 toast 로 한다. 화면이 직접 보여주면 `meta: { silent: true }` 를 준다.
- 폼은 `applyApiError` 로 필드에 표시한다.
