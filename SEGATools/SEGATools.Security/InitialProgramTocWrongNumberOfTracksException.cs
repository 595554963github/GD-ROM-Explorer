namespace SEGATools.Security;

internal class InitialProgramTocWrongNumberOfTracksException : InitialProgramTocException
{
	public InitialProgramTocWrongNumberOfTracksException()
		: base("TOC中指定的轨道数无效")
	{
	}
}
