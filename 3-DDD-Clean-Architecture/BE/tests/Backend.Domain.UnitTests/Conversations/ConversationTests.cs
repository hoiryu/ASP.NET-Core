using Backend.Domain.Common;
using Backend.Domain.Conversations;
using Backend.Domain.Users;

namespace Backend.Domain.UnitTests.Conversations;

public class ConversationTests
{
	private static readonly DateTimeOffset Now = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
	private static readonly MessageContent Hello = MessageContent.Create("hello");

	private readonly UserId _me = UserId.New();
	private readonly UserId _peer = UserId.New();

	[Fact]
	public void Start_rejects_same_user() => Assert.Throws<DomainException>(() => Conversation.Start(_me, _me, Now));

	[Fact]
	public void DirectKey_does_not_depend_on_who_starts() =>
		Assert.Equal(Conversation.Start(_me, _peer, Now).DirectKey, Conversation.Start(_peer, _me, Now).DirectKey);

	[Fact]
	public void Post_assigns_consecutive_sequences_and_updates_activity()
	{
		Conversation conversation = Conversation.Start(_me, _peer, Now);

		Message first = conversation.Post(_me, Hello, Guid.NewGuid(), Now.AddMinutes(1));
		Message second = conversation.Post(_peer, Hello, Guid.NewGuid(), Now.AddMinutes(2));

		Assert.Equal(1, first.Sequence);
		Assert.Equal(2, second.Sequence);
		Assert.Equal(2, conversation.LastMessageSequence);
		Assert.Equal(_peer, second.SenderId);
		Assert.Equal(Now.AddMinutes(2), conversation.LastActivityAt);
	}

	[Fact]
	public void Post_rejects_non_participant()
	{
		Conversation conversation = Conversation.Start(_me, _peer, Now);

		Assert.Throws<DomainException>(() => conversation.Post(UserId.New(), Hello, Guid.NewGuid(), Now));
		Assert.Equal(0, conversation.LastMessageSequence);
	}

	[Fact]
	public void MarkRead_never_goes_backwards()
	{
		Conversation conversation = Conversation.Start(_me, _peer, Now);
		conversation.Post(_me, Hello, Guid.NewGuid(), Now);
		conversation.Post(_me, Hello, Guid.NewGuid(), Now);

		Assert.True(conversation.MarkRead(_peer, 2));
		Assert.False(conversation.MarkRead(_peer, 1));
		Assert.Equal(2, conversation.Participants.Single(p => p.Id == _peer).LastReadSequence);
		Assert.Equal(0, conversation.Participants.Single(p => p.Id == _me).LastReadSequence);
	}

	[Theory]
	[InlineData(-1)]
	[InlineData(1)]
	public void MarkRead_rejects_sequence_out_of_range(long sequence) =>
		Assert.Throws<DomainException>(() => Conversation.Start(_me, _peer, Now).MarkRead(_me, sequence));
}
