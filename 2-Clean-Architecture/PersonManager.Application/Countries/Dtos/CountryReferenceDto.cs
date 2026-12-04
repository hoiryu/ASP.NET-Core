namespace PersonManager.Application.Countries.Dtos;

/// <summary>
/// 다른 요청에서 Country 를 가리킬 때 쓰는 입력 (id 만 받음). 예: {"country": {"id": "..."}}
/// </summary>
public record CountryReferenceDto
{
	public Guid Id { get; init; }
}
