namespace SEGATools.Graphics;

internal class MRImageUnknownColorException : MRImageReadingException
{
	public MRImageUnknownColorException(string message)
		: base($"MR Image Unknown Color Error: {message}")
	{
	}

	public static MRImageUnknownColorException anUnknownColor(byte colorNumber)
	{
		return new MRImageUnknownColorException($"color number {colorNumber} does not exist");
	}
}
