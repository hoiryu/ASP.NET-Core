namespace Backend.Api.Common;

/// <summary>
/// 엔드포인트 그룹. 구현 클래스는 MapEndpoints 가 자동으로 찾아 등록한다
/// </summary>
public interface IEndpointGroup
{
	/// <summary>
	/// 그룹 경로. 기본값은 /api/{클래스 이름 소문자}
	/// </summary>
	static virtual string? RoutePrefix => null;

	static abstract void Map(RouteGroupBuilder groupBuilder);
}
