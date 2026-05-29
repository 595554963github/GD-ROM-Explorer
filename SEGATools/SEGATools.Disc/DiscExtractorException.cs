using System;

namespace SEGATools.Disc;

public class DiscExtractorException : Exception
{
	public DiscExtractorException(string message)
		: base($"光盘提取器错误:{message}")
	{
	}

	public DiscExtractorException(string message, Exception innerException)
		: base($"光盘提取器错误:{message}", innerException)
	{
	}
}
