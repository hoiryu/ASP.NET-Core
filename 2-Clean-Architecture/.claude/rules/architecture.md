---
paths:
  - "PersonManager.*/**"
  - "PersonManager.slnx"
---

# 아키텍처 (Clean Architecture, Jason Taylor 템플릿 방식)

## 계층

```
Api ──► Application ──► Domain
 │          ▲
 └──► Infrastructure
```

| 계층           | 역할                                                     | 규칙 |
| -------------- | -------------------------------------------------------- | ---- |
| Domain         | Entity, Enum, 불변식, DomainException                    | 참조·패키지 없음. setter `private`, 생성은 `Create`, 변경은 Entity 메서드, 위반은 `DomainException`. EF attribute 금지 (Fluent API) |
| Application    | Command·Query 핸들러, Validator, DTO, Behaviours, 포트    | 패키지는 EF Core, FluentValidation, Mediator.Abstractions 만. 입력 검증·참조 존재 확인은 `*CommandValidator`. 매핑은 수동(`*Mappings`) |
| Infrastructure | DbContext, Configurations, Migrations, Gridify, Identity | EF 프로바이더·Gridify·Identity 는 여기서만. `SaveChangesAsync` 가 DB 제약 위반을 `ConflictException`/`ValidationException` 으로 변환 |
| Api            | 엔드포인트, ProblemDetails, 현재 사용자, DI 조립          | 엔드포인트는 `ISender.Send` 만 호출. Infrastructure 타입은 DI 조립과 `MapIdentityApi` 에서만 |

- .NET 11 / C# 15 최신 문법을 사용한다.
- DTO 이름·위치는 `dto.md` 를 따른다.
- Repository·Unit of Work 없음. 핸들러가 `IApplicationDbContext` 를 직접 쓰고 `SaveChangesAsync` 를 한 번 호출한다.
- 유스케이스 하나 = Command/Query + Handler 하나.
- 포트(`Application/Common/Interfaces`) 구현: `IApplicationDbContext` → `Infrastructure/Data`, `IListQueryService` → `Infrastructure/Gridify`, `IIdentityService` → `Infrastructure/Identity`, `IUser` → `Api/Common`.
- Behaviours 순서 (바깥 → 안쪽): Logging → UnhandledException → Authorization → Validation → Performance.

## 폴더 구조

```
PersonManager.Domain/
  Common/  Entities/  Enums/  Exceptions/
PersonManager.Application/
  Common/              AuthorizeAttribute
  Common/Behaviours/   Mediator 파이프라인
  Common/Exceptions/   ValidationException, ConflictException, ForbiddenAccessException
  Common/Interfaces/   포트
  Common/Dtos/         ListQuery, PagedResult<T>, Result
  {기능}/Dtos/                         참조 DTO (여러 Command 가 공유)
  {기능}/Commands|Queries/{UseCase}/   {UseCase}.cs (요청 + 핸들러), Validator, Dtos/
PersonManager.Infrastructure/
  Data/  Gridify/  Identity/
PersonManager.Api/
  Endpoints/           {기능}.cs (IEndpointGroup, 경로 /api/{기능 소문자})
  Common/              엔드포인트 등록, 예외 처리, 쿼리 바인딩, CurrentUser
```

- namespace = `{프로젝트명}.{폴더 경로}`

## 기능 추가 순서

1. Domain: `Entities/` 에 Entity
2. Application: `IApplicationDbContext` 에 DbSet, `{기능}/Commands|Queries/{UseCase}/` 에 요청·핸들러·validator
3. Infrastructure: `Data/Configurations/*Configuration`, DbSet, 목록 조회가 있으면 `Gridify/*GridifyMapper` 등록
4. Api: `Endpoints/{기능}.cs` (자동 등록)
5. `dotnet ef migrations add <이름> --project PersonManager.Infrastructure --startup-project PersonManager.Api --output-dir Data/Migrations`

## 알려진 타협

- MediatR 대신 Mediator(MIT, 소스 생성기). 생성기가 실행 프로젝트에 있어야 해서 `AddMediator` 는 Api 에서 호출한다.
- filter·orderBy 는 Gridify 문법 문자열이고, Entity 속성 이름이 곧 필터 필드 이름이다.
- bulk 수정·삭제는 대상을 건수 제한 없이 메모리로 읽고, 동시 수정은 막지 않는다.
- 로그인 계정은 `ApplicationUser`(`asp_net_users`, PK = `users.id` FK) 로 분리. Domain User 는 `IApplicationDbContext.Users` 명시적 구현으로만 노출한다.
- 가입만 `RegisterUserCommand` 로 직접 구현하고 나머지는 `MapIdentityApi`. email 변경은 `PATCH /api/users` 로만 한다 (메일 발송기가 NoOp).
