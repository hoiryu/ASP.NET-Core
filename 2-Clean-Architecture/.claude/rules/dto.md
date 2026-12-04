---
paths:
  - "PersonManager.*/**"
---

# DTO 규칙

DTO 는 Command·Query 와 주고받는 데이터만 담는 record 이다. 요청 자체(`IRequest<T>` 구현)는 DTO 가 아니라 `{UseCase}Command`/`{UseCase}Query` 이다.

## 이름

| 종류 | 이름 | 용도 | 예 |
|---|---|---|---|
| 응답 | `{이름}ResponseDto` | 핸들러가 돌려주는 값 | `CountryResponseDto`, `UserResponseDto` |
| 요청 | `{이름}RequestDto` | Command 안에 들어가는 입력 (배열 원소 등) | `CountryRequestDto` |
| 참조 | `{이름}ReferenceDto` | 다른 요청에서 Entity 를 id 로 가리키는 입력 | `CountryReferenceDto` (`{"country": {"id": "..."}}`) |

- 접미사 없는 `{이름}Dto` 는 쓰지 않는다 (요청·응답·참조 구분이 안 됨).
- Entity 를 요청·응답에 직접 쓰지 않는다 (생성은 `Create` 로만, 오버포스팅 방지, API 형식과 Domain 분리).

## 위치

- 파일 하나에 DTO 하나, 파일 이름 = 타입 이름.
- 응답: 그 데이터를 조회하는 Query 의 `Queries/{UseCase}/Dtos/`. 같은 응답을 돌려주는 Command 는 이것을 재사용한다.
- 요청: 그것을 받는 Command 의 `Commands/{UseCase}/Dtos/`
- 참조: 여러 Command 가 쓰므로 `{기능}/Dtos/`
- 기능에 속하지 않는 공통 타입: `Common/Dtos/`
- namespace 는 폴더 경로를 따른다 (예: `PersonManager.Application.Countries.Queries.GetCountries.Dtos`).

```
Countries/
  Dtos/CountryReferenceDto.cs
  Commands/CreateCountries/Dtos/CountryRequestDto.cs
  Queries/GetCountries/Dtos/CountryResponseDto.cs
Users/
  Queries/GetUsers/Dtos/UserResponseDto.cs
```

## 매핑

- Entity → ResponseDto, Command → Entity 변경은 `{기능}Mappings` 의 extension 블록에서 수동으로 한다.
