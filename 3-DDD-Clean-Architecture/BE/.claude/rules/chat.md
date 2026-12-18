---
paths:
  - "src/**/Conversations/**"
  - "src/**/*Conversation*"
  - "src/**/*Message*"
  - "src/Backend.Api/Hubs/**"
---

# 1:1 채팅

저장·조회는 REST, 실시간 전달은 SignalR(`/hubs/chat`, 서버 → 클라이언트 전용)이다.

## API (모두 로그인 필요)

| 요청 | 설명 |
|---|---|
| `POST /api/conversations` `{peerId}` | 대화 시작. 이미 있으면 기존 대화방 |
| `GET /api/conversations?page=&pageSize=` | 내 대화방, 최근 활동순 (`peer`, `lastMessage`, `unreadCount`) |
| `GET /api/conversations/{id}/messages?before=&after=&limit=` | 순번 오름차순, `hasMore`. before·after 는 함께 쓸 수 없고 limit 은 1~100 (기본 50) |
| `POST /api/conversations/{id}/messages` `{content, clientMessageId}` | 전송. 본문 최대 2000자 |
| `PUT /api/conversations/{id}/read` `{sequence}` | 그 순번까지 읽음. 뒤로 가지 않음 |

참여자가 아니면 대화방이 없을 때와 똑같이 404 이다 (존재 여부를 알리지 않음).

## Hub 이벤트

| 이벤트 | 내용 |
|---|---|
| `MessageReceived` | `MessageResponseDto`. 보낸 사람의 다른 기기에도 간다 |
| `ConversationRead` | `{conversationId, userId, lastReadSequence}` |

## 클라이언트 규칙

- `clientMessageId` 는 메시지마다 새 UUID. 실패해서 재전송할 때는 같은 값을 쓴다.
- 같은 메시지가 REST 응답과 Hub 로 모두 오므로 `id` 로 중복을 제거하고 `sequence` 로 정렬한다.
- 실시간 전달은 보장되지 않는다. 연결·재연결 후 `after=<마지막 순번>` 으로 `hasMore` 가 false 가 될 때까지 조회한다.
- 토큰이 만료되면 서버가 연결을 끊는다. refresh 후 다시 연결한다 (`accessTokenFactory`).

## 서버 규칙

- `IChatNotifier` 는 `SaveChangesAsync` 가 끝난 뒤 핸들러에서 호출한다. 도메인 이벤트는 저장 **직전**에 발행되므로 쓰지 않는다 (저장에 실패한 메시지가 전달될 수 있음).
- 순번은 `Conversation.Post` 가 매기고 `LastMessageSequence` 동시성 토큰으로 보호한다. 쓰기는 `RetryOnConflictAsync` 로 감싼다.
- Hub 의 access token 은 쿼리스트링으로 오므로 로그에 쿼리를 남기지 않는다 (`Program.cs`).

## 알려진 타협

- 서버 한 대 기준. 여러 대로 늘리면 SignalR backplane(Redis 등)이 필요하다.
- 탈퇴하면 메시지는 남고 `senderId`·`peer` 가 null 이 된다. 두 사람 모두 탈퇴한 대화방은 자동으로 지우지 않는다.
- 첨부 파일, 입력 중 표시, 푸시 알림, 메시지 수정·삭제, 차단, 전송 횟수 제한은 없다.
