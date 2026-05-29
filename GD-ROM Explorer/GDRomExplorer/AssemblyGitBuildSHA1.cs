using System;

namespace GDRomExplorer;

[AttributeUsage(AttributeTargets.Assembly)]
public class AssemblyGitBuildSHA1 : Attribute
{
	public string GitBuildSHA1 { get; private set; }

	public AssemblyGitBuildSHA1(string txt)
	{
		GitBuildSHA1 = txt;
	}
}
