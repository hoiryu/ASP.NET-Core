---
paths:
  - "PersonManager.*/**"
---

# DTO 규칙

DTO 는 동작 없이 계층 사이에 데이터를 나르는 record 이다 (API 입출력과 Repository → 핸들러 내부 전달 모두). 요청 자체(`IRequest<T>` 구현)는 DTO 가 아니라 `{UseCase}Command`/`{UseCase}Query` 이다.

## 이름

| 종류 | 이름 | 용도 | 예 |
|---|---|---|---|
| 응답 | `{이름}ResponseDto` | 핸들러가 돌려주는 값 (API 출력) | `CountryResponseDto`, `UserResponseDto` |
| 요청 | `{이름}RequestDto` | Command 안에 들어가는 입력 (배열 원소 등) | `CountryRequestDto` |
| 참조 | `{이름}ReferenceDto` | 다른 요청에서 Entity 를 id 로 가리키는 입력 | `CountryReferenceDto` (`{"country": {"id": "..."}}`) |
| 조회 결과 | `{이름}ProjectionDto` | Repository 가 핸들러에 돌려주는 내부 조회 결과 (API 로 내보내지 않음) | `UserWithRolesProjectionDto` |

- 접미사 없는 `{이름}Dto` 는 쓰지 않는다 (종류 구분이 안 됨).
- Entity 를 요청·응답·참조에 직접 쓰지 않는다 (생성은 `Create` 로만, 오버포스팅 방지, API 형식과 Domain 분리).
- `ProjectionDto` 는 Application 안에서만 쓰므로 Entity 를 담아도 된다. 핸들러가 `ResponseDto` 로 매핑해서 내보낸다.

## 위치

- 파일 하나에 DTO 하나, 파일 이름 = 타입 이름.
- 응답: 그 데이터를 조회하는 Query 의 `Queries/{UseCase}/Dtos/`. 같은 응답을 돌려주는 Command 는 이것을 재사용한다.
- 요청: 그것을 받는 Command 의 `Commands/{UseCase}/Dtos/`
- 참조: 여러 Command 가 쓰므로 `{기능}/Dtos/`
- 조회 결과: 그것을 돌려주는 Repository 인터페이스 옆 `Common/Repositories/Dtos/`
- 기능에 속하지 않는 공통 타입: `Common/Dtos/`
- namespace 는 폴더 경로를 따른다 (예: `PersonManager.Application.Countries.Queries.GetCountries.Dtos`).

```
Common/
  Repositories/Dtos/UserWithRolesProjectionDto.cs
Countries/
  Dtos/CountryReferenceDto.cs
  Commands/CreateCountries/Dtos/CountryRequestDto.cs
  Queries/GetCountries/Dtos/CountryResponseDto.cs
Users/
  Queries/GetUsers/Dtos/UserResponseDto.cs
```

## 매핑

- Entity → ResponseDto, Command → Entity 변경은 `{기능}Mappings` 의 extension 블록에서 수동으로 한다.
