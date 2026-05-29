using System;

namespace SEGATools.Security;

public class InitialProgramInvalidMRImageException : InitialProgramException
{
	public InitialProgramInvalidMRImageException(int offset, Exception innerException)
		: base($"data at offset 0x{offset:X8} is not a valid MR image", innerException)
	{
	}
}
