using System;

namespace SEGATools.Scanner;

public class FileScannerException : Exception
{
	protected FileScannerException(string message)
		: base(message)
	{
	}

	protected FileScannerException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
