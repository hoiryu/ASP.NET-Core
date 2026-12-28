---
paths:
  - "src/**"
---

# API 목록 조회 쿼리스트링 (Gridify)

목록 조회(예: `GET /api/users`, 관리자 전용)는 Gridify 의 `GridifyQuery` 로 필터·정렬·페이징을 받는다.
쿼리스트링은 Api 의 `PagedQueryParameters` 로 바인딩해 Query 에 넘기고 (범위 검증은 Query 의 `[Range]`), 핸들러가 `PagedRequestDto` 로 Repository 에 전달한다. 응답은 `PagedResponseDto<T>` 이다.

```
?filter=<조건>&orderBy=<정렬>&page=<페이지>&pageSize=<개수>
```

| 파라미터 | 설명 | 기본값 |
|---|---|---|
| `filter` | 검색 조건 | 없음 (전체) |
| `orderBy` | 정렬 | `id` (페이징 순서 고정) |
| `page` | 페이지 번호, 1부터 시작 (1 미만은 400) | 1 |
| `pageSize` | 한 페이지 건수, 1~100 (벗어나면 400) | 20 |

응답은 `{ "count": <필터 결과 전체 건수>, "data": [ <현재 페이지> ] }` 이다.

## 필드

필드 이름은 대소문자를 구분하지 않는다. 허용 필드는 각 기능의 매핑 클래스(`src/Backend.Infrastructure/Gridify/*GridifyMapper.cs`)가 `AddMap` 으로 등록한 것이다 (users: `id`, `name`, `email`, `dateOfBirth`, `gender`, `address`, `receiveNewsLetters` / leave types: `id`, `name`, `defaultDays`).

등록되지 않은 필드나 잘못된 문법이면 400 (`errors.query`: `Field 'xxx' is not mapped` 등) 이다.

## 연산자

| 연산자 | 의미 | 예시 |
|---|---|---|
| `=` | 같음 | `name=Kim` |
| `!=` | 다름 | `name!=Kim` |
| `=*` | 포함 | `name=*Ki` |
| `!*` | 포함하지 않음 | `name!*Ki` |
| `^` | 시작함 | `name^Ki` |
| `!^` | 시작하지 않음 | `name!^Ki` |
| `$` | 끝남 | `name$im` |
| `!$` | 끝나지 않음 | `name!$im` |
| `>` `<` `>=` `<=` | 크기 비교 (날짜, 숫자) | `dateOfBirth>=1990-01-01` |
| `/i` (값 뒤) | 대소문자 무시 | `name=kim/i` |

현재 DB collation 은 대소문자를 구분하지 않으므로 `/i` 는 쓰지 않는다(`name=kim` 도 `Kim` 과 일치).

## 조건 조합

| 기호 | 의미 | 예시 |
|---|---|---|
| `,` | AND | `gender=Male,receiveNewsLetters=true` |
| `\|` | OR | `name=Kim\|name=Lee` |
| `( )` | 묶기 | `(name=*Kim\|name=*Lee),gender=Female` |

## 값 형식

| 타입 | 형식 | 예시 |
|---|---|---|
| 문자열 | 따옴표 없이 | `name=Kim Lee` |
| Guid | 그대로 | `id=00000000-0000-0000-0000-000000000001` |
| 날짜 | ISO 8601 | `dateOfBirth>=2000-01-01` |
| bool | `true` / `false` | `receiveNewsLetters=true` |
| gender | DB 문자열 그대로 | `gender=Male` / `Female` / `Other` |
| null | `null` 키워드 | `address=null`, `address!=null` |

날짜는 시간까지 정확히 일치해야 한다. 하루 전체를 찾으려면 범위로 쓴다:
`filter=dateOfBirth>=2000-01-01,dateOfBirth<2000-01-02`

## 정렬

```
orderBy=name                        오름차순 (기본)
orderBy=name desc                   내림차순
orderBy=gender, name desc     여러 개는 쉼표로, 앞쪽이 우선
```

`orderBy` 를 생략하면 `id` 오름차순으로 정렬한다. ORDER BY 없는 페이징은 순서가 보장되지 않기 때문이다(`src/Backend.Infrastructure` 의 `GridifyPagedQueryService`).

## 특수문자 이스케이프

값 안의 `, | ( ) \ /i` 앞에는 `\` 를 붙인다. 예: `filter=address=Seoul\,\(KR\)` → 값 `Seoul,(KR)`.

## URL 인코딩

`filter` 와 `orderBy` 값은 반드시 URL 인코딩해서 보낸다. 공백, `|`, `^`, `\`, `+`, `&` 는 인코딩하지 않으면 깨질 수 있다.

- JS: `new URLSearchParams({ filter: "name=*Kim|name=*Lee", orderBy: "name desc" })`
- curl: `curl -G URL --data-urlencode "filter=..." --data-urlencode "orderBy=..."`

## 예시

```
# 이름에 "Kim" 이 들어간 여성 사용자, 이름순, 두 번째 페이지 10건
GET /api/users?filter=name=*Kim,gender=Female&orderBy=name&page=2&pageSize=10

# 뉴스레터 구독 중이고 주소가 있는 여성 사용자
GET /api/users?filter=gender=Female,receiveNewsLetters=true,address!=null

# 1990년대생, 생일 빠른 순
GET /api/users?filter=dateOfBirth>=1990-01-01,dateOfBirth<2000-01-01&orderBy=dateOfBirth

# 이메일이 gmail 또는 naver
GET /api/users?filter=email$@gmail.com|email$@naver.com
```

## 생성

User 는 가입(`POST /api/users/register`, 아래 "인증")으로만 만든다.

## 수정·삭제

수정·삭제는 관리자 전용(`Admin`, 아니면 403)이고 `filter` 로 대상을 고르는 엔드포인트 하나뿐이다. 한 건만 바꾸려면 `filter=id=<guid>` 를 쓴다. `orderBy`·`page`·`pageSize` 는 무시하고, 응답은 영향받은 행 수(숫자, 예: `3`)이다.

```
PATCH  /api/users?filter=<조건>       body: UpdateUsersCommand (null 필드는 변경 안 함)
DELETE /api/users?filter=<조건>
```

- `filter` 가 비면 입력 검증이 400 으로 거부 (전체 행 수정·삭제 방지)
- `email` 을 바꿀 때 대상이 여러 행이거나 이미 있는 값이면 유니크 인덱스 위반으로 UPDATE 전체가 실패하고 409 를 반환한다
- 휴가 할당·신청이 있는 사용자는 삭제할 수 없다. 대상 중 한 명이라도 있으면 전체가 실패하고 409 를 반환한다
- 대상 Entity 를 조회한 뒤 Entity 메서드로 변경(삭제는 `RemoveRange`)하고 `SaveChanges` 한 번으로 저장한다. 트랜잭션 하나라서 하나라도 실패하면 전체 롤백

```
# 한 건 수정
PATCH /api/users?filter=id=00000000-0000-0000-0000-000000000001   {"name": "Kim"}

# 여성 사용자 전원 뉴스레터 구독
PATCH /api/users?filter=gender=Female   {"receiveNewsLetters": true}

# 주소가 없는 사용자 삭제
DELETE /api/users?filter=address=null
```

## 인증

가입·로그인·토큰 갱신은 익명이고, 그 외 `/api/users` 는 로그인이 필요하다 (`Authorization: Bearer <accessToken>`, 없으면 401).

```
POST /api/users/register   body: RegisterUserCommand (한 건)              → UserResponseDto
POST /api/users/login      {"email": "test1@mail.com", "password": "1q2w3e4r"}  → {tokenType, accessToken, expiresIn, refreshToken}
POST /api/users/refresh    {"refreshToken": "..."}                        → 새 토큰 (만료·비밀번호/email 변경 시 401)
GET  /api/users/manage/info                                               → {email, isEmailConfirmed}
PATCH /api/users/me        {"name": ...} (null 은 변경 안 함, email 제외)      → UserResponseDto (본인)
GET  /api/users/me                                                        → UserResponseDto (본인, roles 포함)
```

- login·refresh·manage/* 는 ASP.NET Core `MapIdentityApi` 기본 엔드포인트, register 만 직접 구현 (User 와 계정을 함께 생성)
- 가입: `email`(계정명, 중복 → 409)·`password`(8자 이상, 영문 소문자·숫자 포함)·`name` 필수, `phoneNumber` 선택.
- 5번 연속 실패하면 계정이 잠긴다. email 변경은 관리자의 `PATCH /api/users` 로만 한다 (manage/info 의 email 변경은 메일 발송기가 없어 완료되지 않음)
- seed 계정: `test1@mail.com` ~ `test100@mail.com`, 비밀번호 `1q2w3e4r`
- 역할: `Admin` 하나 (`Domain/Users/Roles`). 일반 사용자는 역할 없음. seed 는 `users.json` 의 `Role` (`test1` 만 `Admin`). 관리자 전용 요청은 `[Authorize(Roles = Roles.Admin)]` (없으면 403)

## 오류 응답 (ProblemDetails)

| 상태 | 원인 | 형식 |
|---|---|---|
| 400 | 입력 검증(attribute)·Gridify 필드/문법·Identity 비밀번호 규칙·DB 값 오류 | `errors: { "<속성>": ["메시지"] }` |
| 400 | Domain 규칙 위반, 잘못된 JSON | `detail` |
| 401 | 토큰 없음·만료, 로그인 실패 | |
| 403 | 역할·정책 없음 | |
| 404 | 대상이 없음 | `detail` |
| 409 | 유니크 중복(email), 이미 있는 계정, 휴가 기록이 있는 사용자 삭제 | `detail` |
