using global::Gridify;
using Backend.Domain.Users;
using Backend.Infrastructure.Persistence;

namespace Backend.Infrastructure.Gridify;

/// <summary>
/// 필터·정렬에 허용할 필드 목록 (등록되지 않은 필드는 검증에서 거부)
/// 강타입 ID 는 object 를 거쳐 Guid 로 캐스팅하고, Email 은 ValueObjectDbFunctions 로 문자열로 바꿔야 EF Core 가 SQL 로 변환한다
/// </summary>
public sealed class UserGridifyMapper : GridifyMapper<User>
{
	public UserGridifyMapper()
	{
		AddMap("id", u => (Guid)(object)u.Id);
		AddMap("name", u => u.Name);
		AddMap("email", u => ValueObjectDbFunctions.AsText(u.Email));
		AddMap("dateOfBirth", u => u.DateOfBirth);
		AddMap("gender", u => u.Gender);
		AddMap("address", u => u.Address);
		AddMap("receiveNewsLetters", u => u.ReceiveNewsLetters);
	}
}
