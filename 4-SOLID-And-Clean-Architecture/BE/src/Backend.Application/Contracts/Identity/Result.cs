namespace Backend.Application.Contracts.Identity;

/// <summary>
/// Identity 작업 결과 (템플릿의 Result 를 C# 15 union 으로). switch 로 두 경우를 모두 처리해야 한다
/// </summary>
public readonly union Result(Succeeded, Failed);

public sealed record Succeeded;

/// <param name="Errors">실패 사유 (Identity 규칙 위반 메시지)</param>
public sealed record Failed(string[] Errors);
