using System;

namespace SEGATools.DiscFileSystem;

public class DiscFormatException : Exception
{
	public DiscFormatException(string message)
		: base(message)
	{
	}

	public DiscFormatException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
