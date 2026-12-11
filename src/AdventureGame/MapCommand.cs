namespace AdventureGame;

public class MapCommand : ICommand
{
	public string Verb => ICommand.MAP;

	public bool HasValidArguments(string[] words, out string message)
	{
		message = "MAP takes no arguments.";
		return words.Length == 1;
	}

	public void Execute(Player player, string target)
	{
		Console.WriteLine("                       Archive     Workshop --- Inner Hall");
		Console.WriteLine("                          |           | (Lever)");
		Console.WriteLine("Study --- Entrance --- Gallery --- Storage");
		Console.WriteLine("You are here: " + player.CurrentRoom.Name);
	}

	public string DescribeInterruptedAttempt()
	{
		return "You try to read the map in the dark.";
	}
}