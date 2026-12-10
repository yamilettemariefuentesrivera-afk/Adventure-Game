using System;
using System.IO;
using Xunit;

namespace AdventureGame.Tests;

[Collection("Console I/O")]
public class LeverTests
{
	[Fact]
	public void Activation_ConnectsOriginalRoomsOnceAndAllowsRoundTrip()
	{
		Rooms storage = new Rooms("Storage", "A lit storeroom.");
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Lever lever = new Lever("Lever", storage, workshop, Rooms.NORTH);
		Assert.Same(storage, lever.Source);
		Assert.Same(workshop, lever.Destination);
		Assert.Equal(Rooms.NORTH, lever.Direction);
		storage.PlaceInteractable(lever);
		Player player = new Player(storage);

		Assert.Null(storage.GetNeighbor(Rooms.NORTH));
		Assert.Null(workshop.GetNeighbor(Rooms.SOUTH));
		Assert.False(lever.IsActivated);
		Assert.False(player.TryMove(Rooms.NORTH, out _));
		Assert.Same(storage, player.CurrentRoom);
		Assert.Null(player.ReturnDirection);

		Assert.True(lever.TryActivate(out string enabled));
		Assert.Equal("You pull the Lever. A new passage opens to the NORTH.", enabled);
		Assert.True(lever.IsActivated);
		Assert.Same(workshop, storage.GetNeighbor(Rooms.NORTH));
		Assert.Same(storage, workshop.GetNeighbor(Rooms.SOUTH));
		Assert.Same(storage, player.CurrentRoom);
		Assert.Null(player.ReturnDirection);

		Assert.False(lever.TryActivate(out string repeated));
		Assert.Equal("The Lever has already opened the passage.", repeated);
		Assert.Same(workshop, storage.GetNeighbor(Rooms.NORTH));
		Assert.Same(storage, workshop.GetNeighbor(Rooms.SOUTH));

		Assert.True(player.TryMove(Rooms.NORTH, out _));
		Assert.Same(workshop, player.CurrentRoom);
		Assert.Equal(Rooms.SOUTH, player.ReturnDirection);
		Assert.True(player.TryMove(Rooms.SOUTH, out _));
		Assert.Same(storage, player.CurrentRoom);
		Assert.Equal(Rooms.NORTH, player.ReturnDirection);
	}

	[Fact]
	public void Lever_CanControlPassageOutsideItsPlacementRoom()
	{
		Rooms storage = new Rooms("Storage", "A lit storeroom.");
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Rooms gallery = new Rooms("Gallery", "A lit gallery.");
		Lever lever = new Lever("Brass Lever", storage, workshop, Rooms.NORTH);
		gallery.PlaceInteractable(lever);
		ICommand command = new InteractCommand();

		Assert.Same(lever, gallery.FindInteractable("brass lever"));
		Assert.Null(storage.FindInteractable("Brass Lever"));
		Assert.Contains("You cannot interact", Capture(() =>
				command.Execute(new Player(storage), "BRASS LEVER")));
		Assert.False(lever.IsActivated);
		Assert.Null(storage.GetNeighbor(Rooms.NORTH));
		Assert.Null(workshop.GetNeighbor(Rooms.SOUTH));

		Assert.Contains("You pull the Brass Lever", Capture(() =>
				command.Execute(new Player(gallery), "BRASS LEVER")));
		Assert.True(lever.IsActivated);
		Assert.Same(workshop, storage.GetNeighbor(Rooms.NORTH));
		Assert.Same(storage, workshop.GetNeighbor(Rooms.SOUTH));
		Assert.Null(gallery.GetNeighbor(Rooms.NORTH));
		Assert.Same(lever, Assert.Single(gallery.Interactables));
	}

	[Fact]
	public void Room_SupportsMultipleNamedLeversWithIndependentEffects()
	{
		Rooms gallery = new Rooms("Gallery", "A lit gallery.");
		Rooms storage = new Rooms("Storage", "A lit storeroom.");
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Rooms vault = new Rooms("Vault", "A lit vault.");
		Lever brass = new Lever("Brass Lever", storage, workshop, Rooms.NORTH);
		Lever iron = new Lever("Iron Lever", storage, vault, Rooms.EAST);
		Assert.Empty(gallery.Interactables);
		gallery.PlaceInteractable(brass);
		gallery.PlaceInteractable(iron);

		Assert.Equal(2, gallery.Interactables.Count);
		Assert.Same(brass, gallery.FindInteractable("BRASS LEVER"));
		Assert.Same(iron, gallery.FindInteractable("iron lever"));
		Assert.Null(gallery.FindInteractable("missing"));
		Assert.Throws<ArgumentNullException>(() => gallery.PlaceInteractable(null!));
		Assert.Throws<ArgumentException>(() => gallery.PlaceInteractable(
				new Lever(" ", storage, vault, Rooms.EAST)));
		Assert.Throws<InvalidOperationException>(() => gallery.PlaceInteractable(brass));
		Assert.Throws<InvalidOperationException>(() => gallery.PlaceInteractable(
				new Lever("brass lever", storage, vault, Rooms.EAST)));
		Assert.Throws<NotSupportedException>(() =>
				((System.Collections.Generic.IList<IInteractable>)gallery.Interactables).Clear());
		Assert.Equal(2, gallery.Interactables.Count);

		Player player = new Player(gallery);
		ICommand command = new InteractCommand();
		string before = Capture(() => Program.ShowRoom(player));
		Assert.Contains("Mechanism: Brass Lever (inactive)", before);
		Assert.Contains("Mechanism: Iron Lever (inactive)", before);
		Assert.Contains("You pull the Iron Lever", Capture(() =>
				command.Execute(player, "IRON LEVER")));
		Assert.False(brass.IsActivated);
		Assert.True(iron.IsActivated);
		Assert.Null(storage.GetNeighbor(Rooms.NORTH));
		Assert.Same(vault, storage.GetNeighbor(Rooms.EAST));
		Assert.Same(storage, vault.GetNeighbor(Rooms.WEST));
		string after = Capture(() => Program.ShowRoom(player));
		Assert.Contains("Mechanism: Brass Lever (inactive)", after);
		Assert.Contains("Mechanism: Iron Lever (activated)", after);
		Assert.Contains("You pull the Brass Lever", Capture(() =>
				command.Execute(player, "BRASS LEVER")));
		Assert.Same(workshop, storage.GetNeighbor(Rooms.NORTH));
		Assert.Same(storage, workshop.GetNeighbor(Rooms.SOUTH));
		Assert.Empty(gallery.Items);
	}

	[Fact]
	public void Lever_DirectActivationDoesNotRequirePlacement()
	{
		Rooms storage = new Rooms("Storage", "A lit storeroom.");
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Lever lever = new Lever("Lever", storage, workshop, Rooms.NORTH);

		Assert.Null(storage.FindInteractable("Lever"));
		Assert.True(lever.TryActivate(out _));
		Assert.Same(workshop, storage.GetNeighbor(Rooms.NORTH));
		Assert.Same(storage, workshop.GetNeighbor(Rooms.SOUTH));
	}

	[Fact]
	public void InteractCommand_ValidatesGrammarAndFindsLocalLever()
	{
		Rooms storage = new Rooms("Storage", "A lit storeroom.");
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Lever lever = new Lever("Lever", storage, workshop, Rooms.NORTH);
		storage.PlaceInteractable(lever);
		Player player = new Player(storage);
		ICommand command = new InteractCommand();

		Assert.Equal(ICommand.INTERACT, command.Verb);
		Assert.False(command.HasValidArguments(new[] { ICommand.INTERACT }, out _));
		Assert.True(command.HasValidArguments(new[] { ICommand.INTERACT, "BRASS", "LEVER" }, out _));

		string unavailable = Capture(() => command.Execute(player, "MICROPHONE"));
		Assert.Contains("You cannot interact with MICROPHONE here.", unavailable);
		Assert.Null(storage.GetNeighbor(Rooms.NORTH));

		string activation = Capture(() => command.Execute(player, "LEVER"));
		Assert.Contains("You pull the Lever.", activation);
		Assert.Same(workshop, storage.GetNeighbor(Rooms.NORTH));
	}

	[Fact]
	public void DisplayAndInventory_UseCorrectObjectCategories()
	{
		Rooms storage = new Rooms("Storage", "A lit storeroom.");
		Rooms workshop = new Rooms("Workshop", "A lit workshop.");
		Lever lever = new Lever("Lever", storage, workshop, Rooms.NORTH);
		storage.PlaceInteractable(lever);
		Player player = new Player(storage);

		Assert.Empty(storage.Items);
		Assert.False(player.TryTake("Lever", out _));
		Assert.Empty(player.Inventory);

		string before = Capture(() => Program.ShowRoom(player));
		Assert.Contains("Mechanism: Lever (inactive)", before);
		Assert.Contains("NORTH: (none)", before);

		Assert.True(lever.TryActivate(out _));
		string after = Capture(() => Program.ShowRoom(player));
		Assert.Contains("Mechanism: Lever (activated)", after);
		Assert.Contains("NORTH: Workshop", after);
		Assert.Empty(storage.Items);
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