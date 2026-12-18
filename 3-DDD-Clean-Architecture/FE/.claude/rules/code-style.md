# 코드 스타일

`pnpm lint` (고치기), `pnpm lint:check` (검사만), `pnpm test`.

- 이름: interface 는 `I`, type 은 `T` 로 시작한다. 컴포넌트 파일은 PascalCase, shadcn 파일은 생성된 이름 그대로 둔다.
- 컴포넌트는 화살표 함수와 default export. 라우트 파일의 컴포넌트는 export 하지 않는다 (코드 분할이 안 된다).
- import 는 `@/` 절대경로만 쓴다. 다시 내보내기만 하는 `index.ts` 는 만들지 않는다.
- 환경 변수는 `config/env.ts`, 날짜는 `lib/date.ts` 를 거친다.
- React Compiler 를 쓰므로 `useMemo`·`useCallback` 은 참조가 같아야 하는 라이브러리에 넘길 때만 쓴다.
- `useVirtualizer`, `useTable` 을 쓰는 컴포넌트에는 `'use no memo'` 를 넣는다.
- shadcn 은 Base UI 기반이다. `asChild` 대신 `render={<X />}` 를 쓴다.
- 폼은 react-hook-form + zod 와 `components/form` 의 필드를 쓴다.
- 표는 `DataTable` 을 쓴다. 컬럼은 모듈 최상위에 두거나 memo 한다.
- Enter 로 전송하는 입력란은 `isComposing` 을 확인한다 (한글 조합).
