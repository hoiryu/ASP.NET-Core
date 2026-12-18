using Backend.Domain.Common;
using Backend.Domain.Users;

namespace Backend.Domain.UnitTests.Users;

public class EmailTests
{
	[Fact]
	public void Create_keeps_valid_value() => Assert.Equal("a@b.com", Email.Create("a@b.com").Value);

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("  ")]
	[InlineData("no-at-sign")]
	[InlineData("@b.com")]
	[InlineData("a@")]
	[InlineData("a@b@c")]
	[InlineData("a@b.com\n")]
	public void Create_rejects_invalid_value(string? value) =>
		Assert.Throws<DomainException>(() => Email.Create(value));

	[Fact]
	public void Create_enforces_max_length()
	{
		string longest = new string('a', Email.MaxLength - 2) + "@b";

		Assert.Equal(longest, Email.Create(longest).Value);
		Assert.Throws<DomainException>(() => Email.Create("a" + longest));
	}

	[Fact]
	public void Same_value_is_equal() => Assert.Equal(Email.Create("a@b.com"), Email.Create("a@b.com"));
}
