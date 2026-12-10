using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class GoblinTests
{
	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void Defeat_TransitionsDirectlyToTerminalHealth(bool wounded)
	{
		Player player = new Player(new Rooms("Room", "A room."));
		if (wounded)
		{
			player.ReceiveGoblinAttack();
		}
		player.Defeat();
		Assert.Equal(PlayerHealth.Defeated, player.Health);
		Assert.True(player.IsDefeated);
	}

	[Fact]
	public void GuardedMovement_WoundsThenDefeatsWithoutMoving()
	{
		Rooms storage = new Rooms("Storage", "A lit storeroom.");
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Rooms hall = new Rooms("Inner Hall", "A lit hall.");
		storage.Connect(Rooms.NORTH, workshop);
		workshop.Connect(Rooms.EAST, hall);

		Goblin goblin = new Goblin("Goblin", Rooms.EAST);
		workshop.PlaceGoblin(goblin);
		Player player = new Player(storage);

		Assert.True(player.TryMove(Rooms.NORTH, out _));
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Equal(Rooms.SOUTH, player.ReturnDirection);
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.False(player.IsDefeated);
		Assert.Same(goblin, workshop.FindGuard(Rooms.EAST));

		Assert.False(player.TryMove(Rooms.EAST, out string first));
		Assert.Contains("You are Wounded.", first);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.False(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Equal(Rooms.SOUTH, player.ReturnDirection);

		Assert.False(player.TryMove(Rooms.EAST, out string second));
		Assert.Contains("You have been defeated.", second);
		Assert.Equal(PlayerHealth.Defeated, player.Health);
		Assert.True(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Equal(Rooms.SOUTH, player.ReturnDirection);
	}

	[Fact]
	public void WoundedPlayer_CanLeaveThroughUnguardedExit()
	{
		Rooms storage = new Rooms("Storage", "A lit storeroom.");
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Rooms hall = new Rooms("Inner Hall", "A lit hall.");
		storage.Connect(Rooms.NORTH, workshop);
		workshop.Connect(Rooms.EAST, hall);
		Goblin goblin = new Goblin("Goblin", Rooms.EAST);
		workshop.PlaceGoblin(goblin);
		Player player = new Player(workshop);

		Assert.False(player.TryMove(Rooms.EAST, out _));
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.Null(player.ReturnDirection);
		Assert.True(player.TryMove(Rooms.SOUTH, out string moved));
		Assert.Contains("You move SOUTH to Storage.", moved);
		Assert.Same(storage, player.CurrentRoom);
		Assert.Equal(Rooms.NORTH, player.ReturnDirection);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.False(player.IsDefeated);
	}

	[Fact]
	public void Placement_RejectsMissingExitAndDuplicateGuard()
	{
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Rooms hall = new Rooms("Inner Hall", "A lit hall.");
		Rooms gallery = new Rooms("Gallery", "A lit gallery.");
		Goblin goblin = new Goblin("Goblin", Rooms.EAST);

		Assert.Throws<InvalidOperationException>(() => workshop.PlaceGoblin(goblin));
		Assert.Empty(workshop.Goblins);
		workshop.Connect(Rooms.EAST, hall);
		Assert.Throws<InvalidOperationException>(() => gallery.PlaceGoblin(goblin)); // Gallery has no EAST exit.
		Assert.Empty(gallery.Goblins);

		workshop.PlaceGoblin(goblin);
		Assert.Single(workshop.Goblins);
		Assert.Same(goblin, workshop.Goblins[0]);
		Assert.Throws<InvalidOperationException>(() => workshop.PlaceGoblin(goblin));
		Assert.Throws<InvalidOperationException>(() =>
				workshop.PlaceGoblin(new Goblin("Other Goblin", Rooms.EAST)));
		Assert.Single(workshop.Goblins);
	}

	[Fact]
	public void Placement_AllowsDifferentGuardsOnDistinctExits()
	{
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Rooms eastHall = new Rooms("East Hall", "A lit eastern hall.");
		Rooms northHall = new Rooms("North Hall", "A lit northern hall.");
		workshop.Connect(Rooms.EAST, eastHall);
		workshop.Connect(Rooms.NORTH, northHall);

		Goblin eastGuard = new Goblin("East Goblin", Rooms.EAST);
		Goblin northGuard = new Goblin("North Goblin", Rooms.NORTH);
		workshop.PlaceGoblin(eastGuard);
		workshop.PlaceGoblin(northGuard);

		Assert.Equal(2, workshop.Goblins.Count);
		Assert.Same(eastGuard, workshop.FindGuard(Rooms.EAST));
		Assert.Same(northGuard, workshop.FindGuard(Rooms.NORTH));
		Assert.Contains(eastGuard, workshop.Goblins);
		Assert.Contains(northGuard, workshop.Goblins);
		Assert.Same(eastGuard, workshop.FindGoblin("EAST GOBLIN"));
		Assert.Same(northGuard, workshop.FindGoblin("north goblin"));
		Assert.Null(workshop.FindGoblin("missing"));
		Assert.Throws<ArgumentNullException>(() => workshop.PlaceGoblin(null!));
		Assert.Throws<ArgumentException>(() => workshop.PlaceGoblin(new Goblin(" ", Rooms.NORTH)));
		Rooms westHall = new Rooms("West Hall", "A lit western hall.");
		workshop.Connect(Rooms.WEST, westHall);
		Assert.Throws<InvalidOperationException>(() =>
				workshop.PlaceGoblin(new Goblin("east goblin", Rooms.WEST)));
		Assert.Throws<NotSupportedException>(() =>
				((System.Collections.Generic.IList<Goblin>)workshop.Goblins).Clear());

		Assert.Throws<InvalidOperationException>(() =>
				workshop.PlaceGoblin(new Goblin("Other Goblin", Rooms.EAST)));
		Assert.Equal(2, workshop.Goblins.Count);
		Assert.Same(eastGuard, workshop.FindGuard(Rooms.EAST));
		Assert.Same(northGuard, workshop.FindGuard(Rooms.NORTH));
	}

	[Fact]
	public void UnplacedGoblin_CannotAttackUntilRegistered()
	{
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Rooms hall = new Rooms("Inner Hall", "A lit hall.");
		workshop.Connect(Rooms.EAST, hall);
		Goblin goblin = new Goblin("Goblin", Rooms.EAST);
		Player player = new Player(workshop);
		Player remotePlayer = new Player(hall);

		Assert.Null(workshop.FindGuard(Rooms.EAST));
		Assert.False(goblin.TryBlockPassage(player, Rooms.EAST, out string unplaced));
		Assert.Equal(string.Empty, unplaced);
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.False(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Null(player.ReturnDirection);

		workshop.PlaceGoblin(goblin);
		Assert.Same(goblin, workshop.FindGuard(Rooms.EAST));
		Assert.False(goblin.TryBlockPassage(player, Rooms.SOUTH, out _));
		Assert.False(goblin.TryBlockPassage(remotePlayer, Rooms.EAST, out _));
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.Equal(PlayerHealth.Healthy, remotePlayer.Health);
		Assert.False(remotePlayer.IsDefeated);
		Assert.Same(hall, remotePlayer.CurrentRoom);
		Assert.Null(remotePlayer.ReturnDirection);

		Assert.True(goblin.TryBlockPassage(player, Rooms.EAST, out string first));
		Assert.Contains("You are Wounded.", first);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.False(player.IsDefeated);
		Assert.True(goblin.TryBlockPassage(player, Rooms.EAST, out string second));
		Assert.Contains("You have been defeated.", second);
		Assert.Equal(PlayerHealth.Defeated, player.Health);
		Assert.True(player.IsDefeated);
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Null(player.ReturnDirection);
	}

	[Fact]
	public void UnlitRoom_ConcealsRegisteredGoblinFromPlayerDisplay()
	{
		Rooms darkRoom = new Rooms("Dark Hall", "A hidden hall.", false);
		Rooms hall = new Rooms("Inner Hall", "A lit hall.");
		darkRoom.Connect(Rooms.EAST, hall);
		Goblin goblin = new Goblin("Goblin", Rooms.EAST);
		darkRoom.PlaceGoblin(goblin);
		Player player = new Player(darkRoom);

		string playerView = Capture(() => Program.ShowRoom(player));
		Assert.Same(goblin, darkRoom.FindGuard(Rooms.EAST));

		Assert.Contains("It is dark. You cannot see the room or its contents.", playerView);
		Assert.DoesNotContain("Creature: Goblin", playerView);
		Assert.DoesNotContain("A hidden hall.", playerView);
		Assert.DoesNotContain("Inner Hall", playerView);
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