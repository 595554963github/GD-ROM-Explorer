using System;

namespace SEGATools.Security;

public class InitialProgramFieldParsingException : InitialProgramException
{
	public InitialProgramFieldParsingException(string fieldName, int offset, Exception innerException)
		: base($"the field {fieldName} at offset 0x{offset:X8} is not valid", innerException)
	{
	}
}
