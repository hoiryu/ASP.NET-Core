using Backend.Domain.Common;
using Backend.Domain.LeaveTypes;

namespace Backend.Domain.UnitTests.LeaveTypes;

public class LeaveTypeTests
{
	[Fact]
	public void Create_SetsValuesAndNewId()
	{
		LeaveType leaveType = LeaveType.Create("연차", 15);

		Assert.NotEqual(default, leaveType.Id);
		Assert.Equal("연차", leaveType.Name);
		Assert.Equal(15, leaveType.DefaultDays);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData(" ")]
	public void Create_BlankName_Throws(string? name) =>
		Assert.Throws<DomainException>(() => LeaveType.Create(name, 15));

	[Fact]
	public void Create_NameLength_IsLimited()
	{
		string longest = new('a', LeaveType.NameMaxLength);

		Assert.Equal(longest, LeaveType.Create(longest, 15).Name);
		Assert.Throws<DomainException>(() => LeaveType.Create(longest + "a", 15));
	}

	[Fact]
	public void Create_DefaultDays_AllowsZeroButNotNegative()
	{
		Assert.Equal(0, LeaveType.Create("무급 휴가", 0).DefaultDays);
		Assert.Throws<DomainException>(() => LeaveType.Create("무급 휴가", -1));
	}

	[Fact]
	public void Rename_InvalidName_KeepsOldName()
	{
		LeaveType leaveType = LeaveType.Create("연차", 15);

		Assert.Throws<DomainException>(() => leaveType.Rename(" "));
		Assert.Equal("연차", leaveType.Name);

		leaveType.Rename("병가");
		Assert.Equal("병가", leaveType.Name);
	}

	[Fact]
	public void ChangeDefaultDays_Negative_KeepsOldValue()
	{
		LeaveType leaveType = LeaveType.Create("연차", 15);

		Assert.Throws<DomainException>(() => leaveType.ChangeDefaultDays(-1));
		Assert.Equal(15, leaveType.DefaultDays);

		leaveType.ChangeDefaultDays(20);
		Assert.Equal(20, leaveType.DefaultDays);
	}
}
