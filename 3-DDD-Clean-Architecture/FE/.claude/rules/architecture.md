# 구조

Feature-based 구조 (bulletproof-react 방식)를 쓴다.

```
src/
  main.tsx  router.tsx   조립. lib 에 인증을 연결한다
  routes/                화면 조합, 가드, loader
    _guest/              로그인 전 (login, register)
    _authenticated/      로그인 후 (chats, profile, admin/users)
      -components/       그 라우트에서만 쓰는 컴포넌트 (`-` 로 시작하면 라우트가 아니다)
  features/<기능>/       auth, users, conversations
    api/                 xxxApi(요청), xxxQueries(조회), xxxMutations(쓰기)
    components/  hooks/  stores/
    schemas.ts  types.ts  utils.ts  consts.ts
  components/            공용 UI. ui/ = shadcn, form/ = 폼 필드
  lib/  hooks/  types/  config/
  test/                  테스트 설정
```

feature 안의 폴더는 필요한 것만 만든다.

## 의존 방향

`공용(components·lib·hooks·types·config) → features → routes` 순서로만 쓰인다.

- 공용 코드는 features 와 routes 를 import 하지 않는다.
- feature 끼리 import 하지 않는다. 여러 feature 가 필요하면 routes 에서 조합한다 (예: `NewChatDialog`).
- 위반하면 lint 오류가 난다 (`oxlint.config.ts`). 새 feature 폴더에도 자동으로 적용된다.

## BE 와의 대응

| BE | FE |
|---|---|
| Api | `routes` |
| Application 유스케이스 | `features/*/api` 의 Queries·Mutations |
| Repository | `features/*/api/xxxApi.ts` |
| Infrastructure | `lib/network` (ky, SignalR) |

Repository·Service 클래스는 만들지 않는다. 업무 규칙은 BE 에 있어 전달만 하는 코드가 되고, 캐시는 TanStack Query 가 맡는다.

## 기능 추가 순서

1. `types.ts` 에 BE DTO 타입, `api/xxxApi.ts` 에 요청 함수
2. `api/xxxQueries.ts`, `api/xxxMutations.ts`
3. `components/`
4. `routes/` 에서 조합하고 loader 로 미리 조회

## 라우트

- 로그인 여부는 `_authenticated/route.tsx`, 관리자 여부는 `admin/route.tsx` 가 확인한다. 화면 이동만 막을 뿐이고 데이터는 BE 가 지킨다.
- 목록의 검색·정렬·페이지는 URL search 에 둔다. zod 스키마와 요청 변환은 라우트 옆의 `-xxxSearch.ts` 에 둔다.
- `routeTree.gen.ts` 는 자동 생성된다. 직접 고치지 않고 커밋은 한다.
