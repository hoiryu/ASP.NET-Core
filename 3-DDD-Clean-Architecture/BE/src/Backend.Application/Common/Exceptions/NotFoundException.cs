namespace Backend.Application.Common.Exceptions;

/// <summary>
/// 대상이 없거나, 있다는 사실을 알려주면 안 되는 대상임 → 404
/// </summary>
public sealed class NotFoundException(string message) : Exception(message);
