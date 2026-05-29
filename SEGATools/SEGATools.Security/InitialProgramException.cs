using System;

namespace SEGATools.Security;

public class InitialProgramException : Exception
{
	internal InitialProgramException(string message)
		: base(message)
	{
	}

	internal InitialProgramException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
