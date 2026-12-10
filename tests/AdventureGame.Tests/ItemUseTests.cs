using System;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class ItemUseTests
{
	[Fact]
	public void VirtualUse_SelectsLampOverrideAndOrdinaryItemFallback()
	{
		Rooms gallery = new Rooms("Gallery", "A lit gallery.");
		Lamp lamp = new Lamp("Lamp", "An oil lamp.");
		Item coin = new Item("Old Coin", "A worn coin.");
		gallery.PlaceItem(lamp);
		gallery.PlaceItem(coin);
		Player player = new Player(gallery);
		Assert.True(player.TryTake("Lamp", out _));
		Assert.True(player.TryTake("Old Coin", out _));

		Item selected = lamp;
		Assert.False(selected.TryUse(player, "Goblin", out _));
		Assert.False(lamp.IsOn);
		Assert.True(selected.TryUse(player, null, out _));
		Assert.True(lamp.IsOn);
		Assert.True(selected.TryUse(player, null, out _));
		Assert.False(lamp.IsOn);

		selected = coin;
		Assert.False(selected.TryUse(player, null, out string message));
		Assert.Contains("cannot use", message);
	}

	[Fact]
	public void Lamp_CommandRejectsUncarriedLampAndPreservesOtherLight()
	{
		Rooms archive = new Rooms("Archive", "A dark archive.", false);
		Lamp lamp = new Lamp("Lamp", "An oil lamp.");
		Lamp spare = new Lamp("Spare Lamp", "Another oil lamp.");
		archive.PlaceItem(lamp);
		archive.PlaceItem(spare);
		Player player = new Player(archive);
		Item selected = lamp;
		new UseCommand().Execute(player, "Lamp");
		Assert.False(lamp.IsOn);
		Assert.True(player.TryTake("Lamp", out _));
		Assert.True(player.TryTake("Spare Lamp", out _));
		Assert.True(selected.TryUse(player, null, out _));
		Assert.True(spare.TryUse(player, null, out _));
		Assert.True(selected.TryUse(player, null, out string message));
		Assert.DoesNotContain("The room falls dark.", message);
		Assert.True(Program.HasLight(player));
		Assert.True(spare.TryUse(player, null, out message));
		Assert.Contains("The room falls dark.", message);
		Assert.False(Program.HasLight(player));
	}

	[Fact]
	public void Potion_HealsWoundedPlayerAndConsumesOnlyThatInstance()
	{
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Rooms hall = new Rooms("Inner Hall", "A lit hall.");
		workshop.Connect(Rooms.EAST, hall);
		Goblin goblin = new Goblin("Goblin", Rooms.EAST);
		workshop.PlaceGoblin(goblin);
		Potion potion = new Potion("Potion", "A healing vial.");
		Item coin = new Item("Old Coin", "A worn coin.");
		workshop.PlaceItem(potion);
		workshop.PlaceItem(coin);
		Player player = new Player(workshop);
		Assert.True(player.TryTake("Potion", out _));
		Assert.True(player.TryTake("Old Coin", out _));
		Assert.False(player.TryMove(Rooms.EAST, out _));
		Assert.Equal(PlayerHealth.Wounded, player.Health);

		Item selected = potion;
		Assert.True(selected.TryUse(player, null, out string message));
		Assert.Contains("Healthy", message);
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.False(player.Carries(potion));
		Assert.DoesNotContain(potion, player.Inventory);
		Assert.True(player.Carries(coin));
		Assert.DoesNotContain(potion, workshop.Items);
		Assert.False(selected.TryUse(player, null, out _));
	}

	[Fact]
	public void Potion_WhileHealthyIsNotConsumedAndUncarriedPotionCannotHeal()
	{
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Rooms hall = new Rooms("Inner Hall", "A lit hall.");
		workshop.Connect(Rooms.EAST, hall);
		Goblin goblin = new Goblin("Goblin", Rooms.EAST);
		workshop.PlaceGoblin(goblin);
		Potion potion = new Potion("Potion", "A healing vial.");
		workshop.PlaceItem(potion);
		Player player = new Player(workshop);
		Assert.True(player.TryTake("Potion", out _));

		Assert.False(potion.TryUse(player, "Goblin", out _));
		Assert.True(player.Carries(potion));
		Assert.False(potion.TryUse(player, null, out string healthy));
		Assert.Contains("not needed", healthy);
		Assert.Equal(PlayerHealth.Healthy, player.Health);
		Assert.True(player.Carries(potion));

		Assert.True(player.TryDrop("Potion", out _));
		Assert.False(player.TryMove(Rooms.EAST, out _));
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.False(potion.TryUse(player, null, out _));
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.Contains(potion, workshop.Items);
	}

	[Fact]
	public void Weapon_DefeatsLocalGoblinAndUnblocksInheritedMovement()
	{
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Rooms hall = new Rooms("Inner Hall", "A lit hall.");
		workshop.Connect(Rooms.EAST, hall);
		Goblin goblin = new Goblin("Goblin", Rooms.EAST);
		workshop.PlaceGoblin(goblin);
		Weapon weapon = new Weapon("Weapon", "A sword.");
		workshop.PlaceItem(weapon);
		Player player = new Player(workshop);
		Assert.True(player.TryTake("Weapon", out _));
		Assert.False(player.TryMove(Rooms.EAST, out _));
		Assert.Equal(PlayerHealth.Wounded, player.Health);

		Item selected = weapon;
		Assert.True(selected.TryUse(player, "Goblin", out string message));
		Assert.Contains("defeated", message);
		Assert.DoesNotContain(goblin, workshop.Goblins);
		Assert.Null(workshop.FindGoblin(goblin.Name));
		Assert.Null(workshop.FindGuard(Rooms.EAST));
		Assert.True(player.Carries(weapon));
		Assert.Equal(PlayerHealth.Wounded, player.Health);
		Assert.False(selected.TryUse(player, "Goblin", out string repeated));
		Assert.Contains("Nothing happens", repeated);
		Assert.True(player.TryMove(Rooms.EAST, out _));
		Assert.Same(hall, player.CurrentRoom);
		Assert.Equal(Rooms.WEST, player.ReturnDirection);
		Assert.Equal(PlayerHealth.Wounded, player.Health);
	}

	[Fact]
	public void Weapon_SelectsNamedGoblinAndPreservesOtherGuards()
	{
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Rooms hall = new Rooms("Inner Hall", "A lit hall.");
		Rooms north = new Rooms("North Room", "A lit room.");
		workshop.Connect(Rooms.EAST, hall);
		workshop.Connect(Rooms.NORTH, north);
		Goblin east = new Goblin("East Goblin", Rooms.EAST);
		Goblin northGuard = new Goblin("North Goblin", Rooms.NORTH);
		workshop.PlaceGoblin(east);
		workshop.PlaceGoblin(northGuard);
		Weapon weapon = new Weapon("Weapon", "A sword.");
		workshop.PlaceItem(weapon);
		Player player = new Player(workshop);
		Assert.True(player.TryTake("Weapon", out _));
		Assert.False(weapon.TryUse(player, null, out _));
		Assert.False(weapon.TryUse(player, "Unknown Goblin", out _));
		Assert.Equal(2, workshop.Goblins.Count);
		Assert.True(weapon.TryUse(player, "NORTH GOBLIN", out _));
		Assert.Contains(east, workshop.Goblins);
		Assert.DoesNotContain(northGuard, workshop.Goblins);
		Assert.Null(workshop.FindGoblin("NORTH GOBLIN"));
		Assert.Null(workshop.FindGuard(Rooms.NORTH));
		Assert.Same(east, workshop.FindGuard(Rooms.EAST));
		Assert.True(weapon.TryUse(player, "East Goblin", out _));
		Assert.DoesNotContain(east, workshop.Goblins);
		Assert.Empty(workshop.Goblins);
		Assert.True(player.Carries(weapon));
	}

	[Fact]
	public void Weapon_CommandRejectsUncarriedAndRemoteTargets()
	{
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Rooms hall = new Rooms("Inner Hall", "A lit hall.");
		workshop.Connect(Rooms.EAST, hall);
		Goblin goblin = new Goblin("Goblin", Rooms.EAST);
		workshop.PlaceGoblin(goblin);
		Weapon weapon = new Weapon("Weapon", "A sword.");
		hall.PlaceItem(weapon);
		Player player = new Player(workshop);
		UseCommand command = new UseCommand();
		command.Execute(player, "Weapon ON Goblin");
		Assert.Same(goblin, workshop.FindGuard(Rooms.EAST));
		Player remote = new Player(hall);
		Assert.True(remote.TryTake("Weapon", out _));
		command.Execute(remote, "Weapon ON Goblin");
		Assert.Same(goblin, workshop.FindGuard(Rooms.EAST));
		Assert.False(workshop.RemoveGoblin(new Goblin("Goblin", Rooms.EAST)));
	}
}

