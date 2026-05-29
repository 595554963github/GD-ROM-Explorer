using System;

namespace SEGATools.Security;

internal class InitialProgramTocException : Exception
{
	internal InitialProgramTocException(string message)
		: base(message)
	{
	}

	internal InitialProgramTocException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
