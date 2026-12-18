# 서버 데이터

`컴포넌트 → useQuery → queryFn → xxxApi → httpClient(ky) → BE`

## 요청 (`lib/network/httpClient.ts`)

- 요청은 `httpClient` 로만 보낸다. 토큰 첨부, 만료 전 갱신, 401 이면 갱신 후 한 번 재시도, `ApiError` 변환을 맡는다.
- 요청·응답 공통 처리는 `lib/network/interceptors/` 에 한 파일에 하나씩 두고 `httpClient` 생성자에서 연결한다.
- 로그인·가입·토큰 갱신만 `httpClient.anonymous` 를 쓴다.
- 자동 재시도는 TanStack Query 에만 둔다. ky 에도 켜면 요청이 몇 배로 늘어난다.

## 조회

- `queryOptions` 를 돌려주는 함수로 만들어 컴포넌트와 loader 가 함께 쓴다. `queryFn` 의 `signal` 은 ky 까지 넘긴다.
- loader 는 `queryClient.query({ ...options, staleTime: 'static' })` 를 쓴다 (`ensureQueryData`, `prefetchQuery` 는 deprecated).

## 오류

- 안내는 `lib/queryClient.ts` 가 toast 로 한다. 화면이 직접 보여주면 `meta: { silent: true }` 를 준다.
- 폼은 `applyApiError` 로 필드에 표시한다.

## 채팅 캐시

- 대화방·메시지 캐시는 `conversationCache.ts` 에서만 바꾼다. Hub 이벤트와 전송 응답이 같은 함수를 지난다.
- 메시지는 `id` 로 중복을 없애고 `sequence` 로 정렬한다. 순번이 비거나 다시 연결되면 `after` 로 빠진 것을 받는다.
- 메시지에 `useInfiniteQuery` 를 쓰지 않는다. 페이지를 조회하는 동안 온 실시간 메시지가 응답에 덮여 사라진다.
- 보내는 중이거나 실패한 메시지는 `outboxStore` 에 둔다. 다시 보낼 때 같은 `clientMessageId` 를 써야 중복 저장되지 않는다.
- 대화방 단건 조회 API 가 없어 `useConversation` 이 목록에서 찾는다.
- 로그아웃하면 `_guest` 가 `resetUserData` 로 캐시와 outbox 를 비운다. 사용자별 상태를 새로 만들면 이 함수에 더한다.
