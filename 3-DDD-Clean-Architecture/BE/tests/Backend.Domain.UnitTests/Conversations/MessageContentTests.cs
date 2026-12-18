using Backend.Domain.Common;
using Backend.Domain.Conversations;

namespace Backend.Domain.UnitTests.Conversations;

public class MessageContentTests
{
	[Theory]
	[InlineData(null)]
	[InlineData(" \n")]
	public void Create_rejects_blank(string? value) =>
		Assert.Throws<DomainException>(() => MessageContent.Create(value));

	[Fact]
	public void Create_enforces_max_length()
	{
		string longest = new('a', MessageContent.MaxLength);

		Assert.Equal(longest, MessageContent.Create(longest).Value);
		Assert.Throws<DomainException>(() => MessageContent.Create(longest + "a"));
	}
}
