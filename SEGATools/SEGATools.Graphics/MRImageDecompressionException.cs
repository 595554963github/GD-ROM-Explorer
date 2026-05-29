using System;

namespace SEGATools.Graphics;

internal class MRImageDecompressionException : MRImageReadingException
{
	public MRImageDecompressionException(string message)
		: base($"MR Image Decompression Error: {message}")
	{
	}

	public MRImageDecompressionException(string message, Exception innerException)
		: base($"MR Image Decompression Error: {message}", innerException)
	{
	}
}
