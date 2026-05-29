using System;

namespace SEGATools.Graphics;

internal class MRImageReadingException : Exception
{
	public MRImageReadingException(string message)
		: base(message)
	{
	}

	public MRImageReadingException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
