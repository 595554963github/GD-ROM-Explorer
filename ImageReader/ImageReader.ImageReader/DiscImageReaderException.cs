using System;

namespace ImageReader.ImageReader;

public class DiscImageReaderException : Exception
{
	public DiscImageReaderException(string message)
		: base($"ISOReader Error: {message}")
	{
	}

	public DiscImageReaderException(string message, Exception innerException)
		: base($"ISOReader Error: {message}", innerException)
	{
	}
}
