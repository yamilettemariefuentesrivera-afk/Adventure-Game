using static AdventureGame.Rooms;

namespace AdventureGame.Tests;

public class RoomConnectionTests
{
	[Fact]
	public void Connect_RejectsOccupiedForwardExitWithoutChangingLinks()
	{
		var (entrance, gallery, _) = RoomTests.CreateDungeon();
		Rooms workshop = new Rooms("Workshop", "A workroom.");

		Assert.Throws<InvalidOperationException>(() => entrance.Connect(EAST, workshop));
		Assert.Same(gallery, entrance.East);
		Assert.Same(entrance, gallery.West);
		Assert.Null(workshop.West);
	}

	[Fact]
	public void Connect_RejectsOccupiedReverseExitWithoutChangingLinks()
	{
		var (entrance, gallery, _) = RoomTests.CreateDungeon();
		Rooms workshop = new Rooms("Workshop", "A workroom.");

		Assert.Throws<InvalidOperationException>(() => workshop.Connect(EAST, gallery));
		Assert.Null(workshop.East);
		Assert.Same(entrance, gallery.West);
	}

	[Fact]
	public void Connect_RejectsSelfConnection()
	{
		Rooms room = new Rooms("Isolated", "No exits.");

		Assert.Throws<InvalidOperationException>(() => room.Connect(NORTH, room));
		Assert.Null(room.North);
		Assert.Null(room.South);
	}

	[Fact]
	public void Connect_RejectsUnknownDirection()
	{
		Rooms first = new Rooms("First", "First room.");
		Rooms second = new Rooms("Second", "Second room.");

		Assert.Throws<ArgumentException>(() => first.Connect("UP", second));
		Assert.Null(first.North);
		Assert.Null(second.South);
	}

	[Fact]
	public void Connect_RejectsNullNeighbor()
	{
		Rooms first = new Rooms("First", "First room.");

		Assert.Throws<ArgumentNullException>(() => first.Connect(EAST, null!));
		Assert.Null(first.East);
	}
}