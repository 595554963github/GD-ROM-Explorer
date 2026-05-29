using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using SEGATools.UserProcess;
using SEGATools.VirtualFile;

namespace SEGATools.Scanner;

public class FileScanner : UserProcessBase
{

	private static readonly int MAX_ASCII_STRING_LENGTH = 128;

	public event AsyncOperationProgressChangedEventHandler FileScanningProgressChanged
	{
		add
		{
			base.AsyncOperationProgressChanged += value;
		}
		remove
		{
			base.AsyncOperationProgressChanged -= value;
		}
	}

	public event AsyncOperationCompletedEventHandler FileScanningCompleted
	{
		add
		{
			base.AsyncOperationCompleted += value;
		}
		remove
		{
			base.AsyncOperationCompleted -= value;
		}
	}

	public FileScanner()
	{
	}

	public FileScanner(IContainer container)
		: base(container)
	{
	}

	public List<T> ScanFile<T>(IVirtualFile file, FileScannerPattern pattern, IFileScannerResultConverter<T> resultConverter)
	{
		return DoFileScanning(file, new List<FileScannerPattern> { pattern }, resultConverter, null)[pattern];
	}

	public void ScanFileAsync<T>(IVirtualFile file, FileScannerPattern pattern, IFileScannerResultConverter<T> resultConverter, object taskId)
	{
		ScanFilesAsync(file, new List<FileScannerPattern> { pattern }, resultConverter, taskId);
	}

	public void ScanFileAsync<T>(IVirtualFile file, List<FileScannerPattern> patterns, IFileScannerResultConverter<T> resultConverter, object taskId)
	{
		ScanFilesAsync(file, patterns, resultConverter, taskId);
	}

	public void ScanFilesAsync<T>(IVirtualFile file, List<FileScannerPattern> patterns, IFileScannerResultConverter<T> resultConverter, object taskId)
	{
		AsyncOperation asyncOp = CreateAsyncOperation(taskId);
		var f = file; var p = patterns; var r = resultConverter;
		System.Threading.Tasks.Task.Run(() => FileScannerWorker(f, p, r, asyncOp));
	}

	private void FileScannerWorker<T>(IVirtualFile file, List<FileScannerPattern> patterns, IFileScannerResultConverter<T> resultConverter, AsyncOperation asyncOp)
	{
		Exception exception = null;
		try
		{
			CheckArguments(file, patterns);
			DoFileScanning(file, patterns, resultConverter, asyncOp);
		}
		catch (Exception ex)
		{
			exception = ex;
			UserProcessBase.logger.DebugFormat("无法扫描文件{0}: {1}", file.VirtualName, ex);
		}
		if (!TaskCanceled(asyncOp))
		{
		}
		ReportCompletion(string.Empty, exception, asyncOp);
	}

	private void CheckArguments(IVirtualFile file, List<FileScannerPattern> patterns)
	{
		if (patterns == null || patterns.Count == 0)
		{
			throw FileScannerWrongArgumentsException.aNotValidArgument("patterns");
		}
		if (file == null || file.FileInputStream == null)
		{
			throw FileScannerWrongArgumentsException.aNotValidArgument("file");
		}
	}

	private Dictionary<FileScannerPattern, List<T>> DoFileScanning<T>(IVirtualFile file, List<FileScannerPattern> patterns, IFileScannerResultConverter<T> resultConverter, AsyncOperation asyncOp)
	{
		Dictionary<FileScannerPattern, List<T>> dictionary = new Dictionary<FileScannerPattern, List<T>>(patterns.Count);
		foreach (FileScannerPattern pattern in patterns)
		{
			dictionary[pattern] = new List<T>();
		}
		UserProcessBase.logger.DebugFormat("正在扫描{0}...", file.VirtualName);
		foreach (FileScannerPattern pattern2 in patterns)
		{
			using BinaryReader binaryReader = new BinaryReader(file.FileInputStream, Encoding.ASCII);
			binaryReader.BaseStream.Seek(0L, SeekOrigin.Begin);
			while (binaryReader.BaseStream.Position < binaryReader.BaseStream.Length)
			{
				int num = 0;
				try
				{
					num = Convert.ToInt32(binaryReader.BaseStream.Length - binaryReader.BaseStream.Position);
					int num2 = Math.Min(num, MAX_ASCII_STRING_LENGTH);
					string input = new string(binaryReader.ReadChars(num2));
					if (pattern2.Match(input))
					{
						UserProcessBase.logger.DebugFormat("找到模式{0}的字符串: {1}", pattern2, pattern2.CapturedString);
						T val = ConvertResult(pattern2.MatchResult, resultConverter);
						if (val != null)
						{
							dictionary[pattern2].Add(val);
						}
					}
					else if (num2 > 0)
					{
						binaryReader.BaseStream.Seek(-num2 + 1, SeekOrigin.Current);
					}
				}
				catch (OverflowException arg)
				{
					UserProcessBase.logger.ErrorFormat("无法计算流中的剩余字节数:{0}", arg);
				}
			}
		}
		return dictionary;
	}

	private T ConvertResult<T>(Match match, IFileScannerResultConverter<T> resultConverter)
	{
		try
		{
			return resultConverter.ToResult(match);
		}
		catch (FileScannerResultConverterException arg)
		{
			UserProcessBase.logger.ErrorFormat("无法将匹配结果转换为{0}:{1}", resultConverter.GetType().AssemblyQualifiedName, arg);
		}
		return default(T);
	}
}
