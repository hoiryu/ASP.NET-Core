using Backend.Domain.Common;

namespace Backend.Domain.UnitTests.Common;

public class EntityTests
{
	private static readonly Guid Id = Guid.NewGuid();

	[Fact]
	public void Same_type_and_id_are_equal_even_if_values_differ()
	{
		Room first = new(Id, "a");
		Room second = new(Id, "b");

		Assert.True(first == second);
		Assert.True(first.Equals((object)second));
		Assert.Equal(first.GetHashCode(), second.GetHashCode());
	}

	[Fact]
	public void Different_ids_are_not_equal() => Assert.True(new Room(Id, "a") != new Room(Guid.NewGuid(), "a"));

	[Fact]
	public void Different_types_with_same_id_are_not_equal() => Assert.False(new Room(Id, "a").Equals(new Person(Id)));

	[Fact]
	public void Entities_without_id_are_equal_only_to_themselves()
	{
		Room room = new(Guid.Empty, "a");

		Assert.True(room.Equals(room));
		Assert.False(room.Equals(new Room(Guid.Empty, "a")));
	}

	[Fact]
	public void Null_is_handled()
	{
		Room? none = null;

		Assert.True(none == null);
		Assert.False(new Room(Id, "a") == none);
	}

	private sealed class Room : Entity<Guid>
	{
		public Room(Guid id, string name)
		{
			Id = id;
			Name = name;
		}

		public string Name { get; }
	}

	private sealed class Person : Entity<Guid>
	{
		public Person(Guid id) => Id = id;
	}
}
