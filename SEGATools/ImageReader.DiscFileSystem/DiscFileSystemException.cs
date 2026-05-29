using System;

namespace ImageReader.DiscFileSystem;

public class DiscFileSystemException : Exception
{
	public DiscFileSystemException(string message)
		: base($"Disc File-System Error: {message}")
	{
	}

	public DiscFileSystemException(string message, Exception innerException)
		: base($"Disc File-System Error: {message}", innerException)
	{
	}

	public static DiscFileSystemException noFileSystemFoundException()
	{
		return new DiscFileSystemException("no file-system found!");
	}
}
