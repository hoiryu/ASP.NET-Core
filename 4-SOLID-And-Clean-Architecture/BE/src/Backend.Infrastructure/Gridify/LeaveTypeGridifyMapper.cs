using global::Gridify;
using Backend.Domain.LeaveTypes;

namespace Backend.Infrastructure.Gridify;

/// <summary>
/// 필터·정렬에 허용할 필드 목록 (등록되지 않은 필드는 검증에서 거부)
/// 강타입 ID 는 object 를 거쳐 Guid 로 캐스팅해야 EF Core 가 SQL 로 변환한다
/// </summary>
public sealed class LeaveTypeGridifyMapper : GridifyMapper<LeaveType>
{
	public LeaveTypeGridifyMapper()
	{
		AddMap("id", t => (Guid)(object)t.Id);
		AddMap("name", t => t.Name);
		AddMap("defaultDays", t => t.DefaultDays);
	}
}
