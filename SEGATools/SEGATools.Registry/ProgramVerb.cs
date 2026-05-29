namespace SEGATools.Registry;

public class ProgramVerb
{
	private string command;

	private string name;

	public string Command => command;

	public string Name => name;

	public ProgramVerb(string name, string command)
	{
		this.name = name;
		this.command = command;
	}
}
