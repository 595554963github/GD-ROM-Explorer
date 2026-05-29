using System;

namespace GDRomExplorer;

[AttributeUsage(AttributeTargets.Assembly)]
public class AssemblyGitBuildBranch : Attribute
{
	public string GitBuildBranch { get; private set; }

	public AssemblyGitBuildBranch(string txt)
	{
		GitBuildBranch = txt;
	}
}
