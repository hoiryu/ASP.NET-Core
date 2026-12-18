using Backend.Domain.Common;
using Backend.Domain.Users;
using Backend.Domain.Users.Events;

namespace Backend.Domain.UnitTests.Users;

public class UserTests
{
	[Fact]
	public void Create_assigns_id_and_raises_registered_event()
	{
		User user = CreateUser();

		Assert.NotEqual(Guid.Empty, user.Id.Value);
		Assert.Equal(new UserRegisteredEvent(user.Id), Assert.Single(user.DomainEvents));
	}

	[Theory]
	[InlineData(null)]
	[InlineData(" ")]
	public void Create_rejects_blank_name(string? name) =>
		Assert.Throws<DomainException>(() => User.Create(name, Email.Create("a@b.com"), null, null, null, false));

	[Fact]
	public void Rename_rejects_too_long_name_and_keeps_old_value()
	{
		User user = CreateUser();

		Assert.Throws<DomainException>(() => user.Rename(new string('a', User.NameMaxLength + 1)));
		Assert.Equal("Kim", user.Name);
	}

	[Fact]
	public void ChangeGender_rejects_undefined_value() =>
		Assert.Throws<DomainException>(() => CreateUser().ChangeGender((Gender)99));

	[Fact]
	public void ChangeEmail_updates_value_and_raises_event()
	{
		User user = CreateUser();
		user.ClearDomainEvents();
		Email newEmail = Email.Create("new@b.com");

		user.ChangeEmail(newEmail);

		Assert.Equal(newEmail, user.Email);
		Assert.Equal(new UserEmailChangedEvent(user.Id, newEmail), Assert.Single(user.DomainEvents));
	}

	[Fact]
	public void ChangeEmail_to_same_value_raises_nothing()
	{
		User user = CreateUser();
		user.ClearDomainEvents();

		user.ChangeEmail(Email.Create("a@b.com"));

		Assert.Empty(user.DomainEvents);
	}

	[Fact]
	public void GetAge_is_null_without_date_of_birth() => Assert.Null(CreateUser().GetAge(new DateTime(2026, 1, 1)));

	private static User CreateUser() => User.Create("Kim", Email.Create("a@b.com"), null, null, null, false);
}
