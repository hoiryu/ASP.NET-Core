---
paths:
  - "src/**"
---

# DTO 규칙

DTO 는 동작 없이 계층 사이에 데이터를 나르는 record 이다 (API 입출력과 Repository → 핸들러 내부 전달 모두). 요청 자체(`IRequest<T>` 구현)는 DTO 가 아니라 `{UseCase}Command`/`{UseCase}Query` 이다.

## 이름

| 종류 | 이름 | 용도 | 예 |
|---|---|---|---|
| 응답 | `{이름}ResponseDto` | 핸들러가 돌려주는 값 (API 출력) | `UserResponseDto` |
| 요청 | `{이름}RequestDto` | Command 안에 들어가는 입력 (배열 원소 등) | `OrderItemRequestDto` |
| 참조 | `{이름}ReferenceDto` | 다른 요청에서 Entity 를 id 로 가리키는 입력 | `ProductReferenceDto` (`{"product": {"id": "..."}}`) |
| 조회 결과 | `{이름}ProjectionDto` | Repository 가 핸들러에 돌려주는 내부 조회 결과 (API 로 내보내지 않음) | `UserWithRolesProjectionDto` |

- 접미사 없는 `{이름}Dto` 는 쓰지 않는다 (종류 구분이 안 됨).
- Entity 를 요청·응답·참조에 직접 쓰지 않는다 (생성은 Entity 의 생성 메서드로만, 오버포스팅 방지, API 형식과 Domain 분리).
- `ProjectionDto` 는 Application 안에서만 쓰므로 Entity 를 담아도 된다. 핸들러가 `ResponseDto` 로 매핑해서 내보낸다.

## 위치

- 파일 하나에 DTO 하나, 파일 이름 = 타입 이름.
- 응답: 여러 유스케이스가 쓰면 `Features/{기능}/Dtos/`, 하나만 쓰면 그 유스케이스의 `Commands|Queries/{UseCase}/Dtos/`
- 요청: 그것을 받는 Command 의 `Commands/{UseCase}/Dtos/`
- 참조: 여러 Command 가 쓰므로 `Features/{기능}/Dtos/`
- 조회 결과: 그것을 돌려주는 Repository 인터페이스 옆 `Contracts/Persistence/Repositories/Dtos/`
- 기능에 속하지 않는 공통 타입: `Features/Common/Dtos/` (`PagedRequestDto`, `PagedResponseDto<T>`)
- namespace 는 폴더 경로를 따른다 (예: `Backend.Application.Features.Users.Dtos`).

```
Contracts/
  Persistence/Repositories/Dtos/UserWithRolesProjectionDto.cs
Features/
  Users/Dtos/UserResponseDto.cs
```

## 매핑

- 강타입 ID·Value Object 는 DTO 에 넣지 않고 기본 타입(`user.Id.Value`, `user.Email.Value`)으로 풀어서 담는다.
- Entity → ResponseDto, Command → Entity 변경은 `architecture.md` 의 "매핑" 을 따른다 (`{기능}Mappings` extension 블록).
