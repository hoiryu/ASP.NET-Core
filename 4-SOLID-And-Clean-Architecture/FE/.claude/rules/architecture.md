# 구조

화면은 기능별(`features/`)로, API 코드는 `repositories/` 와 `services/` 에 모은다.

```
src/
  main.tsx  router.tsx     조립. Provider 를 감싸고 network 에 인증을 연결한다
  routes/                  화면 조합, 가드, loader
    (unauthenticated)/     로그인 전 (login, register)
    (authenticated)/       로그인 후
      profile/index.tsx    내 정보
      -components/         그 라우트에서만 쓰는 컴포넌트 (`-` 로 시작하면 라우트가 아니다)
  features/<기능>/         auth, users
    components/  hooks/
    schemas.ts  utils.ts  constants.ts
  services/                TanStack Query 옵션과 캐시 갱신 (baseService, authService, userService)
                           sessionService = 로그인 세션 (토큰 보관·갱신)
  repositories/            HTTP 요청 (baseRepository, authRepository, userRepository)
  components/              공용 UI. ui/ = shadcn, form/ = 폼 필드
  contexts/                전역 Provider 와 그 값을 읽는 hook
  stores/                  전역 상태 (tokenStore). 한 기능만 쓰는 상태는 그 feature 의 stores/ 에 둔다
  network/                 httpClient, queryClient, apiError, 인증 연결
    interceptors/          요청·응답 공통 처리
  utils/                   date, cn, formError 같은 공용 함수
  constants/               env, 공용 상수
  types/                   api.ts 와 BE DTO 타입 (auth.ts, user.ts)
  hooks/                   공용 hook
  test/                    테스트 설정
```

feature 안의 폴더는 필요한 것만 만든다.

## 의존 방향

`공용 → repositories → services → features → routes` 순서로만 쓰인다.
공용은 components·contexts·network·stores·utils·constants·hooks·types 이다.

- 아래 계층은 위 계층을 import 하지 않는다. DTO 타입은 repositories 도 쓰므로 feature 가 아니라 `types/` 에 둔다.
- 컴포넌트와 라우트는 Service 만 쓴다. Repository 와 `httpClient` 를 직접 부르지 않는다.
- 여러 feature 가 같은 Service 를 써도 된다. feature 끼리는 import 하지 않고, 여러 feature 의 컴포넌트가 필요하면 routes 에서 조합한다.
- 위반하면 lint 오류가 나게 한다 (`oxlint.config.ts`).

## Repository 와 Service

둘 다 클래스로 만들고 공통 로직은 `BaseRepository`, `BaseService` 를 상속해 쓴다. 작성법은 `data-fetching.md` 를 따른다.

- **Repository**: HTTP 요청만 한다. 캐시와 화면을 모른다.
- **Service**: `queryOptions`·`mutationOptions` 를 돌려주고 쓰기 후 캐시를 갱신한다. 업무 규칙은 BE 에 있으므로 여기서 다시 구현하지 않는다.
- **`sessionService`**: 토큰 갱신이 React 밖(`httpClient`, 라우트 가드)에서 일어나므로 옵션이 아니라 값을 바로 돌려준다. `main.tsx` 가 `httpClient.loadAuth` 로 연결한다.
- 공통 CRUD 가 맞지 않는 기능(예: `auth`)은 상속하지 않는다.
- 모든 인스턴스를 한 파일에 등록하지 않는다. 화면 하나만 열어도 전체 API 코드가 함께 로드된다.

## Provider (`contexts/`)

- 한 파일에 하나씩 `XxxProvider.tsx` 로 두고, 값을 읽는 `useXxx` hook 은 `hooks/` 가 아니라 `contexts/` 에 함께 둔다.
- 앱 전체에서 쓰는 것만 둔다 (예: 테마). `main.tsx` 에서 감싼다.
- 서버 데이터는 TanStack Query, 로그인 토큰은 `stores/tokenStore` 가 맡으므로 Context 에 넣지 않는다.
- 공용 코드이므로 features 를 import 하지 않는다. 특정 기능의 값이 필요하면 `main.tsx` 에서 props 로 넘긴다.

## BE 와의 대응

| BE | FE |
|---|---|
| Api | `routes` |
| Application 유스케이스 | `services` 의 옵션 메서드 |
| Repository | `repositories` |
| Infrastructure | `network` (ky) |

| BE Aggregate | feature | Repository·Service | BE API |
|---|---|---|---|
| User | `auth`, `users` | `auth*`, `session*`, `user*` | `/api/users` |

## 기능 추가 순서

1. `types/` 에 BE DTO 타입
2. `repositories/xxxRepository.ts`
3. `services/xxxService.ts`
4. `features/<기능>/components/`
5. `routes/` 에서 조합하고 loader 로 미리 조회

## 라우트

- 화면은 `폴더/index.tsx` 로 만든다 (`login/index.tsx` → `/login`). 그 화면만 쓰는 파일은 같은 폴더에 `-` 로 시작하는 이름으로 둔다.
- `(폴더)` 는 URL 에 나오지 않는다. 안에 `route.tsx` 를 두면 하위 화면 전체의 레이아웃과 가드가 된다. **`route.tsx` 를 지우면 가드도 사라진다.**
- 로그인 여부는 `(authenticated)/route.tsx` 가 확인한다. 화면 이동만 막을 뿐이고 데이터는 BE 가 지킨다.
- 목록의 검색·정렬·페이지는 URL search 에 둔다. zod 스키마와 요청 변환은 라우트 옆의 `-xxxSearch.ts` 에 둔다.
- `routeTree.gen.ts` 는 자동 생성된다. 직접 고치지 않고 커밋은 한다.
