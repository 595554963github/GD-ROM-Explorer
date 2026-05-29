using System;

namespace SEGATools.Graphics;

internal class MRImageIdentifierMissingException : MRImageReadingException
{
	public MRImageIdentifierMissingException(string message)
		: base($"MR Image Identifier Missing Error: {message}")
	{
	}

	public MRImageIdentifierMissingException(string message, Exception innerException)
		: base($"MR Image Identifier Missing Error: {message}", innerException)
	{
	}
}
