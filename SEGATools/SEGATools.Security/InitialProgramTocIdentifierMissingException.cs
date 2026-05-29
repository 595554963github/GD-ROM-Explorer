namespace SEGATools.Security;

internal class InitialProgramTocIdentifierMissingException : InitialProgramTocException
{
	public InitialProgramTocIdentifierMissingException()
		: base("缺失TOC标识符")
	{
	}
}
