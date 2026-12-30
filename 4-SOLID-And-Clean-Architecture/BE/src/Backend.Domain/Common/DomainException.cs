namespace Backend.Domain.Common;

/// <summary>
/// 도메인 규칙(불변식) 위반 → 400
/// </summary>
public sealed class DomainException(string message) : Exception(message);
