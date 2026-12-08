namespace AdventureGame;

public class Rooms
{
	public const string NORTH = "NORTH";
	public const string SOUTH = "SOUTH";
	public const string EAST = "EAST";
	public const string WEST = "WEST";

	public string Name { get; }
	public string Description { get; set; }

	public Rooms? North { get; private set; }
	public Rooms? South { get; private set; }
	public Rooms? East { get; private set; }
	public Rooms? West { get; private set; }

	public Rooms(string name, string description)
	{
		Name = name;
		Description = description;
	}

	public Rooms? GetNeighbor(string direction)
	{
		return direction switch
		{
			NORTH => North,
			SOUTH => South,
			EAST => East,
			WEST => West,
			_ => null
		};
	}

	public static string GetReciprocalDirection(string direction)
	{
		return direction switch
		{
			NORTH => SOUTH,
			SOUTH => NORTH,
			EAST => WEST,
			WEST => EAST,
			_ => throw new ArgumentException($"Use {NORTH}, {SOUTH}, {EAST}, or {WEST}.", nameof(direction))
		};
	}

	public void Connect(string direction, Rooms room)
	{
		ArgumentNullException.ThrowIfNull(room, nameof(room));

		if (ReferenceEquals(this, room))
		{
			throw new InvalidOperationException("A room cannot be its own neighbor.");
		}

		string reciprocalDirection = GetReciprocalDirection(direction);

		Rooms? thereFromHere = this.GetNeighbor(direction);
		Rooms? hereFromThere = room.GetNeighbor(reciprocalDirection);

		if (thereFromHere is not null || hereFromThere is not null)
		{
			throw new InvalidOperationException("One or both rooms have a preexisting connection.");
		}

		this.SetNeighbor(direction, room);
		room.SetNeighbor(reciprocalDirection, this);
	}

	private void SetNeighbor(string direction, Rooms neighbor)
	{
		switch (direction)
		{
			case NORTH: North = neighbor; break;
			case SOUTH: South = neighbor; break;
			case EAST: East = neighbor; break;
			case WEST: West = neighbor; break;
			default: throw new ArgumentException($"Use {NORTH}, {SOUTH}, {EAST}, or {WEST}.", nameof(direction));
		}
	}
}