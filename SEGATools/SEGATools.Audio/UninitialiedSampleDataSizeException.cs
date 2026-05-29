using System;

namespace SEGATools.Audio;

internal class UninitialiedSampleDataSizeException : Exception
{
	public UninitialiedSampleDataSizeException(string message)
		: base(message)
	{
	}
}
