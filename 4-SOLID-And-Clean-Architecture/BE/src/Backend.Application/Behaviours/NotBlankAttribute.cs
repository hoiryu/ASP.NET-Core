using System.ComponentModel.DataAnnotations;

namespace Backend.Application.Behaviours;

/// <summary>
/// 빈 문자열·공백만 있는 값을 거부하고 null 은 통과 (수정 요청에서 null 은 변경 안 함). 필수 값은 [Required]
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class NotBlankAttribute : ValidationAttribute
{
	/// <summary>
	/// false 면 null 도 거부. [JsonIgnore] 속성에 [Required] 를 붙이면 OpenAPI 문서 생성이 실패하므로 그때 대신 쓴다
	/// </summary>
	public bool AllowNull { get; init; } = true;

	public override bool IsValid(object? value) =>
		value is null ? AllowNull : value is not string text || !string.IsNullOrWhiteSpace(text);
}
