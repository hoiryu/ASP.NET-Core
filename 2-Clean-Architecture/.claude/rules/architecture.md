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
| Application    | Command·Query 핸들러, Validator, DTO, Behaviours, 포트    | 패키지는 FluentValidation, Mediator.Abstractions 만 (EF Core 참조 없음). 입력 검증·참조 존재 확인은 `*CommandValidator`. 매핑은 수동(`*Mappings`) |
| Infrastructure | DbContext, Repository, Configurations, Migrations, Gridify, Identity | EF Core·Gridify·Identity 는 여기서만. `SaveChangesAsync` 가 DB 제약 위반을 `ConflictException`/`ValidationException` 으로 변환 |
| Api            | 엔드포인트, ProblemDetails, 현재 사용자, DI 조립          | 엔드포인트는 `ISender.Send` 만 호출. Infrastructure 타입은 DI 조립과 `MapIdentityApi` 에서만 |

- .NET 11 / C# 15 최신 문법을 사용한다.
- DTO 이름·위치는 `dto.md` 를 따른다.
- 핸들러는 `I{기능}Repository` 로 조회·추가·삭제하고, 마지막에 `IUnitOfWork.SaveChangesAsync` 를 한 번 호출한다. 인터페이스에 EF 타입(`IQueryable`, `DbSet`)을 넣지 않는다.
- Repository 와 `IUnitOfWork` 는 요청마다 같은 `ApplicationDbContext` 를 써서 트랜잭션 하나로 저장된다 (Identity 계정 저장 포함).
- 유스케이스 하나 = Command/Query + Handler 하나.
- 포트 구현: `Common/IUnitOfWork` → `Infrastructure/Persistence/ApplicationDbContext`, `Common/Repositories/I{기능}Repository` → `Infrastructure/Persistence/Repositories`, `IIdentityService` → `Infrastructure/Identity`, `IUser` → `Api/Common`.
- Behaviours 순서 (바깥 → 안쪽): Logging → UnhandledException → Authorization → Validation → Performance.

## 폴더 구조

```
PersonManager.Domain/
  Common/  Common/Enums/  Common/Exceptions/  Entities/
PersonManager.Application/
  Common/              AuthorizeAttribute, Result, 포트 (IUnitOfWork, IIdentityService, IUser)
  Common/Behaviours/   Mediator 파이프라인
  Common/Exceptions/   ValidationException, ConflictException, ForbiddenAccessException
  Common/Repositories/ 포트 (I{기능}Repository), `Dtos/` 에 조회 결과 `*ProjectionDto`
  Common/Dtos/         ListRequestDto, PagedResponseDto<T>
  {기능}/Dtos/                         참조 DTO (여러 Command 가 공유)
  {기능}/Commands|Queries/{UseCase}/   {UseCase}.cs (요청 + 핸들러), Validator, Dtos/
PersonManager.Infrastructure/
  Persistence/  Persistence/Repositories/  Gridify/  Identity/
PersonManager.Api/
  Endpoints/           {기능}.cs (IEndpointGroup, 경로 /api/{기능 소문자})
  Common/              엔드포인트 등록, 예외 처리, 쿼리 바인딩, CurrentUser
```

- namespace = `{프로젝트명}.{폴더 경로}`

## 기능 추가 순서

1. Domain: `Entities/` 에 Entity
2. Application: `Common/Repositories/I{기능}Repository`, `{기능}/Commands|Queries/{UseCase}/` 에 요청·핸들러·validator
3. Infrastructure: `Persistence/Configurations/*Configuration`, `Persistence/Repositories/{기능}Repository` (DI 등록), 목록 조회가 있으면 `Gridify/*GridifyMapper` 등록
4. Api: `Endpoints/{기능}.cs` (자동 등록)
5. `dotnet ef migrations add <이름> --project PersonManager.Infrastructure --startup-project PersonManager.Api --output-dir Persistence/Migrations`

## 알려진 타협

- MediatR 대신 Mediator(MIT, 소스 생성기). 생성기가 실행 프로젝트에 있어야 해서 `AddMediator` 는 Api 에서 호출한다.
- filter·orderBy 는 Gridify 문법 문자열이고, Entity 속성 이름이 곧 필터 필드 이름이다.
- bulk 수정·삭제는 대상을 건수 제한 없이 메모리로 읽고, 동시 수정은 막지 않는다.
- 로그인 계정은 `ApplicationUser`(`asp_net_users`, PK = `users.id` FK) 로 분리. `ApplicationDbContext.Users` 는 Identity 계정이라 Domain User 는 `UserRepository` 가 `Set<User>()` 로 다룬다.
- 가입만 `RegisterUserCommand` 로 직접 구현하고 나머지는 `MapIdentityApi`. email 변경은 `PATCH /api/users` 로만 한다 (메일 발송기가 NoOp).
