using System;

namespace SEGATools.Security;

public class InitialProgramReleaseDateParsingException : InitialProgramException
{
	public InitialProgramReleaseDateParsingException(string releaseDate, Exception innerException)
		: base($"无效的发布日期\"{releaseDate}\"", innerException)
	{
	}
}
