namespace Backend.Application.Common.Exceptions;

/// <summary>
/// 로그인했지만 권한(역할·정책)이 없음 → 403
/// </summary>
public class ForbiddenAccessException() : Exception;
