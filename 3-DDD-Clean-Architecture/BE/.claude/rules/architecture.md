---
paths:
  - "src/**"
  - "tests/**"
  - "Backend.slnx"
---

# 아키텍처 (DDD + Clean Architecture, Jason Taylor 템플릿 방식)

## 계층

```
Api ──► Application ──► Domain
 │          ▲
 └──► Infrastructure
```

| 계층           | 역할                                                     | 규칙 |
| -------------- | -------------------------------------------------------- | ---- |
| Domain         | Aggregate, Value Object, 도메인 이벤트, 불변식            | 패키지는 Mediator.Abstractions 만 (이벤트의 `INotification`). EF attribute 금지 (Fluent API) |
| Application    | Command·Query·이벤트 핸들러, Validator, DTO, Behaviours, 포트 | 패키지는 FluentValidation, Mediator.Abstractions 만 (EF Core 참조 없음). 입력 검증은 `*CommandValidator`. 매핑은 수동(`*Mappings`) |
| Infrastructure | DbContext, Repository, Configurations, Migrations, Gridify, Identity | EF Core·Gridify·Identity 는 여기서만. `SaveChangesAsync` 가 DB 제약 위반을 `ConflictException`/`ValidationException` 으로 변환 |
| Api            | 엔드포인트, ProblemDetails, 현재 사용자, DI 조립          | 엔드포인트는 `ISender.Send` 만 호출. Infrastructure 타입은 DI 조립과 `MapIdentityApi` 에서만 |

- .NET 11 / C# 15 최신 문법을 사용한다.
- 패키지 버전은 `Directory.Packages.props` 에만 적는다. 경고는 오류로 처리한다 (`Directory.Build.props`).
- DTO 이름·위치는 `dto.md`, 채팅은 `chat.md` 를 따른다.
- 유스케이스 하나 = Command/Query + Handler 하나.
- Behaviours 순서 (바깥 → 안쪽): Logging → UnhandledException → Authorization → Validation → Performance. 이벤트(`INotification`)에는 적용되지 않는다.

## 용어집 (유비쿼터스 언어)

코드·API·문서·대화에서 같은 말을 쓴다. 새 개념을 넣을 때는 여기에 먼저 적는다.

| 용어 | 코드 | 뜻 |
|---|---|---|
| 사용자 | `User` | 가입한 사람. 로그인 정보는 계정이 따로 가진다 |
| 계정 | `ApplicationUser` | 로그인용 email·비밀번호·역할. 도메인이 아니라 Infrastructure(Identity) 개념 |
| 대화방 | `Conversation` | 두 사용자의 1:1 대화. 같은 두 사람에게 하나뿐 |
| 참여자 | `ConversationParticipant` | 대화방에 속한 사용자. 탈퇴하면 빠진다 |
| 상대 | `Peer` | 내가 본 대화방의 다른 참여자 |
| 대화 시작 | `Conversation.Start` | 대화방을 만드는 일 |
| 메시지 | `Message` | 대화방에 남긴 글. 저장 후 바뀌지 않는다 (보낸 사람이 탈퇴하면 보낸 사람만 비움) |
| 전송 | `Conversation.Post` | 다음 순번의 메시지를 만드는 일 |
| 순번 | `Sequence` | 대화방 안에서 1부터 빈틈없이 늘어나는 메시지 번호 |
| 읽음 | `Conversation.MarkRead` | 참여자가 어느 순번까지 봤는지 기록하는 일. 뒤로 가지 않는다 |

Bounded Context 는 하나다 (사용자 + 채팅). 같은 말이 다른 뜻으로 쓰이기 시작하면 나눈다.

## DDD 규칙

- **Aggregate Root**: `AggregateRoot<TId>` 상속. setter 는 `private`, 생성은 정적 메서드, 변경은 메서드로만 하고 위반은 `DomainException`. 메서드 이름은 도메인 용어로 짓고(`Conversation.Start`, `Post`), 마땅한 말이 없을 때만 `Create` 를 쓴다. 내부 Entity(`Entity<TId>`)는 Root 의 메서드로만 바꾼다.
- **트랜잭션**: 하나에 Aggregate 하나만 바꾼다. 예외는 아래 "알려진 타협" 에 이유와 함께 적는다.
- **Entity 동등성**: 타입과 ID 가 같으면 같다 (`Entity<TId>`). 내부 Entity 의 ID 는 그 Aggregate 안에서만 유일하다.
- **ID**: Aggregate 마다 `readonly record struct {이름}Id(Guid Value)`. 생성 메서드에서 `New()` 로 만든다 (DB 생성 안 함).
- **Value Object**: `private` 생성자 + `Create` 검증을 가진 `sealed record` (예: `Email`). 만들어진 값은 항상 유효하다.
- **다른 Aggregate 참조**: 객체가 아니라 ID 로만 한다.
- **Repository**: Aggregate Root 단위로만 둔다 (`I{이름}Repository`). EF 타입(`IQueryable`, `DbSet`)을 노출하지 않고, 핸들러가 마지막에 `IUnitOfWork.SaveChangesAsync` 를 한 번 호출한다.
- **도메인 이벤트**: `DomainEvent` 상속, 이름은 과거형 + `Event`. Aggregate 안에서 `Raise` 하고, 핸들러는 `{기능}/EventHandlers/` 에 둔다.

## 도메인 이벤트 처리

`DispatchDomainEventsInterceptor` 가 저장 **직전**에 발행한다. 핸들러의 변경은 같은 트랜잭션으로 저장되고, 핸들러가 실패하면 저장도 취소된다.

- 핸들러 안에서 `SaveChangesAsync` 를 호출하지 않는다.
- 메일 발송·외부 API 호출은 저장 실패 시 되돌릴 수 없으므로 하지 않는다. 필요해지면 Outbox 를 도입한다.
- 동기 `SaveChanges` 는 이벤트가 있으면 예외를 던진다.

## 폴더 구조

```
src/Backend.Domain/
  Common/              Entity, AggregateRoot, DomainEvent, Guard, DomainException
  {기능}/              Aggregate, ID, Value Object, Enum
  {기능}/Events/       도메인 이벤트
src/Backend.Application/
  Common/              AuthorizeAttribute, Result, 포트 (IUnitOfWork, IIdentityService, IUser, IChatNotifier), RetryOnConflictAsync
  Common/Behaviours/   Mediator 파이프라인
  Common/Exceptions/   ValidationException, ConflictException, ForbiddenAccessException, NotFoundException
  Common/Repositories/ 포트 (I{이름}Repository), `Dtos/` 에 조회 결과 `*ProjectionDto`
  Common/Dtos/         ListRequestDto, PagedResponseDto<T>
  {기능}/Commands|Queries/{UseCase}/   {UseCase}.cs (요청 + 핸들러), Validator, Dtos/
  {기능}/EventHandlers/                도메인 이벤트 핸들러
src/Backend.Infrastructure/
  Persistence/  Persistence/{Configurations,Converters,Interceptors,Migrations,Repositories,Seeds}/
  Gridify/  Identity/
src/Backend.Api/
  Endpoints/           {기능}.cs (IEndpointGroup, 경로 /api/{기능 소문자})
  Hubs/                SignalR Hub, IChatNotifier 구현
  Common/              엔드포인트 등록, 예외 처리, 쿼리 바인딩, CurrentUser
tests/Backend.Domain.UnitTests/   Aggregate·Value Object 규칙 (DB 없음)
```

- namespace = `{프로젝트명}.{폴더 경로}`

## 기능 추가 순서

1. Domain: `{기능}/` 에 ID, Value Object, Aggregate, 이벤트 + 단위 테스트
2. Application: `Common/Repositories/I{이름}Repository`, `{기능}/Commands|Queries/{UseCase}/` 에 요청·핸들러·validator
3. Infrastructure: `Converters/` 에 ID·Value Object converter (`ApplicationDbContext.ConfigureConventions` 에 등록), `Configurations/`, `Repositories/` (DI 등록), 목록 조회가 있으면 `Gridify/*GridifyMapper` 등록
4. Api: `Endpoints/{기능}.cs` (자동 등록)
5. `dotnet ef migrations add <이름> --project src/Backend.Infrastructure --startup-project src/Backend.Api --output-dir Persistence/Migrations`

## 로컬 실행

1. `dotnet tool restore`
2. `src/Backend.Api/appsettings.Development.example.json` 을 `appsettings.Development.json` 으로 복사
3. `docker compose up -d --wait` (SQL Server, 포트 1434)
4. `dotnet ef database update --project src/Backend.Infrastructure --startup-project src/Backend.Api`
   (연결 문자열이 Development 설정에 있으므로 `ASPNETCORE_ENVIRONMENT=Development` 필요)
5. `dotnet run --project src/Backend.Api` → http://localhost:4000/swagger

테스트는 `dotnet test --solution Backend.slnx` (Microsoft.Testing.Platform).

## 알려진 타협

DDD 정석과 다르게 한 것:

- 메시지 전송은 `Conversation`(순번)과 `Message` 를 한 트랜잭션에 저장한다. 순번이 빈틈없고 겹치지 않아야 재연결한 클라이언트가 놓친 메시지를 정확히 찾기 때문이다. `Message` 를 `Conversation` 안에 넣으면 전송할 때마다 모든 메시지를 읽어야 해서 나눴다.
- User 일괄 수정·삭제(관리자용)는 여러 `User` 를 한 트랜잭션에 저장한다. 하나라도 실패하면 전체를 되돌리기 위해서다.
- Repository 인터페이스는 Domain 이 아니라 Application 에 둔다. 조회용 `*ProjectionDto` 도 돌려주기 때문이다.
- Domain 이 `Mediator.Abstractions` 를 참조한다 (`INotification`). Jason Taylor 템플릿의 `MediatR.Contracts` 참조와 같다.

그 밖의 것:

- MediatR 대신 Mediator(MIT, 소스 생성기). 생성기가 실행 프로젝트에 있어야 해서 `AddMediator` 는 Api 에서 호출한다.
- converter 로 저장하는 값은 LINQ 에서 `.Value` 로 조회할 수 없다. 문자열 검색이 필요한 `Email` 은 `EmailDbFunctions.AsText`, ID 는 `(Guid)(object)` 캐스팅을 쓴다 (`UserGridifyMapper`).
- filter·orderBy 는 Gridify 문법 문자열이고, 허용 필드는 `*GridifyMapper` 에 하나씩 등록한다.
- User bulk 수정·삭제는 대상을 건수 제한 없이 메모리로 읽고, 동시 수정은 막지 않는다.
- 로그인 계정은 `ApplicationUser`(`asp_net_users`)로 분리하고 `user_id` 로 `users` 를 참조한다 (두 Id 값은 같음). `ApplicationDbContext.Users` 는 Identity 계정이라 Domain User 는 `UserRepository` 가 `Set<User>()` 로 다룬다.
- 가입만 `RegisterUserCommand` 로 직접 구현하고 나머지는 `MapIdentityApi`. email 변경은 관리자의 `PATCH /api/users` 로만 한다 (메일 발송기가 NoOp).
