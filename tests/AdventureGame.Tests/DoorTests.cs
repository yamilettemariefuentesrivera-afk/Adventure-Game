using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class DoorTests
{
	[Fact]
	public void TryOpen_RequiresExactCarriedKeyAndDoesNotConsumeIt()
	{
		Rooms gallery = new Rooms("Gallery", "A lit gallery.");
		Item key = new Item("Iron Key", "The compatible key.");
		Item lookalike = new Item("Iron Key", "A different key.");
		Door door = new Door("Iron Door", key);
		Player player = new Player(gallery);

		Assert.True(door.IsLocked);
		Assert.False(door.IsOpen);
		Assert.False(door.TryOpen(player, out _));

		gallery.PlaceItem(lookalike);
		Assert.True(player.TryTake("Iron Key", out _));
		Assert.False(door.TryOpen(player, out _));
		Assert.True(door.IsLocked);
		Assert.False(door.IsOpen);

		gallery.PlaceItem(key);
		Assert.True(player.TryTake("Iron Key", out _));
		Assert.True(door.TryOpen(player, out string message));
		Assert.Equal("You unlock and open the Iron Door.", message);
		Assert.False(door.IsLocked);
		Assert.True(door.IsOpen);
		Assert.Contains(key, player.Inventory);
		Assert.Equal(2, player.Inventory.Count);
		Assert.False(door.TryOpen(player, out string again));
		Assert.Equal("The Iron Door is already open.", again);
	}

	[Fact]
	public void UnlockedDoor_OpensWithoutAKey()
	{
		Door door = new Door("Wooden Door");
		Player player = new Player(new Rooms("Hall", "A lit hall."));

		Assert.False(door.IsLocked);
		Assert.False(door.IsOpen);
		Assert.True(door.TryOpen(player, out string message));
		Assert.Equal("You open the Wooden Door.", message);
		Assert.True(door.IsOpen);
	}

	[Fact]
	public void AttachDoor_UsesOneReferenceAndRejectsConflicts()
	{
		Rooms gallery = new Rooms("Gallery", "A lit gallery.");
		Rooms storage = new Rooms("Storage", "A lit storeroom.");
		gallery.Connect(Rooms.EAST, storage);
		Door door = new Door("Iron Door");

		gallery.AttachDoor(Rooms.EAST, door);
		Assert.Same(door, gallery.GetDoor(Rooms.EAST));
		Assert.Same(door, storage.GetDoor(Rooms.WEST));
		Assert.Same(door, storage.FindDoor("IRON DOOR"));

		Assert.Throws<InvalidOperationException>(() =>
			gallery.AttachDoor(Rooms.EAST, new Door("Other Door")));
		Assert.Same(door, gallery.GetDoor(Rooms.EAST));
		Assert.Same(door, storage.GetDoor(Rooms.WEST));
	}

	[Fact]
	public void AttachDoor_RejectsMissingPassageWithoutMutation()
	{
		Rooms first = new Rooms("First", "A lit room.");
		Rooms second = new Rooms("Second", "A lit room.");
		Door door = new Door("Iron Door");

		Assert.Throws<InvalidOperationException>(() => first.AttachDoor(Rooms.EAST, door));
		Assert.Null(first.GetDoor(Rooms.EAST));
		Assert.Null(second.GetDoor(Rooms.WEST));
	}

	[Fact]
	public void TryMove_RejectsClosedDoorWithoutChangingReturnDirection()
	{
		Rooms entrance = new Rooms("Entrance", "A lit entrance.");
		Rooms gallery = new Rooms("Gallery", "A lit gallery.");
		Rooms storage = new Rooms("Storage", "A lit storeroom.");
		entrance.Connect(Rooms.EAST, gallery);
		gallery.Connect(Rooms.EAST, storage);
		Item key = new Item("Iron Key", "The compatible key.");
		Door door = new Door("Iron Door", key);
		gallery.AttachDoor(Rooms.EAST, door);
		gallery.PlaceItem(key);
		Player player = new Player(entrance);

		Assert.True(player.TryMove(Rooms.EAST, out _));
		Assert.Equal(Rooms.WEST, player.ReturnDirection);
		Assert.False(player.TryMove(Rooms.EAST, out string blocked));
		Assert.Equal("The Iron Door is closed. You cannot pass.", blocked);
		Assert.Same(gallery, player.CurrentRoom);
		Assert.Equal(Rooms.WEST, player.ReturnDirection);

		Assert.True(player.TryTake("Iron Key", out _));
		Assert.True(door.TryOpen(player, out _));
		Assert.True(player.TryMove(Rooms.EAST, out _));
		Assert.Same(storage, player.CurrentRoom);
		Assert.Equal(Rooms.WEST, player.ReturnDirection);
		Assert.True(player.TryMove(Rooms.WEST, out _));
		Assert.Same(gallery, player.CurrentRoom);
		Assert.Equal(Rooms.EAST, player.ReturnDirection);
	}

	[Fact]
	public void OpenCommand_UsesInheritedInterfaceAndArgumentRules()
	{
		ICommand command = new OpenCommand();

		Assert.Equal(ICommand.OPEN, command.Verb);
		Assert.False(command.HasValidArguments(new[] { ICommand.OPEN }, out _));
		Assert.True(command.HasValidArguments(new[] { ICommand.OPEN, "IRON", "DOOR" }, out _));
	}

	[Fact]
	public void RoomDisplay_ShowsDoorButConcealsUnlitArchive()
	{
		Rooms gallery = new Rooms("Gallery", "A lit gallery.");
		Rooms storage = new Rooms("Storage", "A lit storeroom.");
		Rooms archive = new Rooms("Archive", "A dark archive.", false);
		gallery.Connect(Rooms.EAST, storage);
		gallery.Connect(Rooms.NORTH, archive);
		Item key = new Item("Iron Key", "A cold iron key.");
		Door door = new Door("Iron Door", key);
		gallery.AttachDoor(Rooms.EAST, door);
		archive.PlaceItem(key);

		Player galleryPlayer = new Player(gallery);
		string visible = Capture(() => Program.ShowRoom(galleryPlayer));
		Assert.Contains("EAST door: Iron Door (locked)", visible);

		Player archivePlayer = new Player(archive);
		string hidden = Capture(() => Program.ShowRoom(archivePlayer));
		Assert.Contains("It is dark. You cannot see the room or its contents.", hidden);
		Assert.DoesNotContain("A dark archive.", hidden);
		Assert.DoesNotContain("Iron Key", hidden);
	}

	private static string Capture(Action action)
	{
		TextWriter original = Console.Out;
		using StringWriter output = new StringWriter();

		try
		{
			Console.SetOut(output);
			action();
		}
		finally
		{
			Console.SetOut(original);
		}

		return output.ToString();
	}
}