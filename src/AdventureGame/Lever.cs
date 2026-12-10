using System;

namespace AdventureGame;

public class Lever : IInteractable
{
    public string Name { get; }
    public Rooms Source { get; }
    public Rooms Destination { get; }
    public string Direction { get; }
    public bool IsActivated => ReferenceEquals(Source.GetNeighbor(Direction), Destination);
    public string Status => IsActivated ? "activated" : "inactive";

    public Lever(string name, Rooms source, Rooms destination, string direction)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        if (direction != Rooms.NORTH && direction != Rooms.SOUTH &&
            direction != Rooms.EAST && direction != Rooms.WEST)
        {
            throw new ArgumentException("Use a cardinal direction.", nameof(direction));
        }

        if (ReferenceEquals(source, destination))
        {
            throw new InvalidOperationException("A Lever cannot connect a room to itself.");
        }

        Name = name;
        Source = source;
        Destination = destination;
        Direction = direction;
    }

    public bool TryActivate(out string message)
    {
        if (IsActivated)
        {
            message = $"The {Name} has already opened the passage.";
            return false;
        }

        Source.Connect(Direction, Destination);
        message = $"You pull the {Name}. A new passage opens to the {Direction}.";
        return true;
    }

    public bool TryInteract(out string message)
    {
        return TryActivate(out message);
    }
}