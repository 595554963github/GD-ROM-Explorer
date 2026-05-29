using System;

namespace SEGATools.Scanner;

public class FileScannerResultConverterException : Exception
{
	protected FileScannerResultConverterException(string message)
		: base(message)
	{
	}

	protected FileScannerResultConverterException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public static FileScannerResultConverterException aParsingException(Exception innerException)
	{
		return new FileScannerResultConverterException("无法解析文件扫描器结果", innerException);
	}
}
