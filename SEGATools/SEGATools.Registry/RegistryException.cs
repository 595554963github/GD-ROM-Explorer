using System;

namespace SEGATools.Registry;

public class RegistryException : ApplicationException
{
	public RegistryException()
	{
	}

	public RegistryException(string message)
		: base(message)
	{
	}

	public RegistryException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
