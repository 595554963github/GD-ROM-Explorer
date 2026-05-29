using System;

namespace SEGATools.Scanner;

public class FileScannerWrongArgumentsException : FileScannerException
{
	private FileScannerWrongArgumentsException(string message)
		: base($"字符串扫描器参数错误:{message}")
	{
	}

	private FileScannerWrongArgumentsException(string message, Exception innerException)
		: base($"字符串扫描器参数错误:{message}", innerException)
	{
	}

	public static FileScannerWrongArgumentsException aNotValidArgument(string argumentName)
	{
		return new FileScannerWrongArgumentsException($"参数\"{argumentName}\"是无效的");
	}
}
