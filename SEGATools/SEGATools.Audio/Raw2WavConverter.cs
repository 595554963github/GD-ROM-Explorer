using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using SEGATools.UserProcess;
using SEGATools.VirtualFile;

namespace SEGATools.Audio;

public class Raw2WavConverter : UserProcessBase
{

	private static readonly int BUFFER_SIZE = 524288;

	public AudioConversionSettings AudioConversionSettings { get; set; }

	public event AsyncOperationProgressChangedEventHandler ConversionProgressChanged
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

	public event AsyncOperationCompletedEventHandler ConversionCompleted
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

	public Raw2WavConverter()
	{
		AudioConversionSettings = AudioConversionSettings.defaultAudioConvOptions();
	}

	public Raw2WavConverter(IContainer container)
		: base(container)
	{
		AudioConversionSettings = AudioConversionSettings.defaultAudioConvOptions();
	}

	public void ConvertAsync(IList<IVirtualFile> InputFiles, string outputPath, object taskId)
	{
		AsyncOperation asyncOp = CreateAsyncOperation(taskId);
		var files = InputFiles; var path = outputPath;
		System.Threading.Tasks.Task.Run(() => ConvertRaw2WavWorker(files, path, asyncOp));
	}

	private void ConvertRaw2WavWorker(IList<IVirtualFile> inputFiles, string outputPath, AsyncOperation asyncOp)
	{
		long num = 0L;
		long num2 = 0L;
		Exception exception = null;
		foreach (IVirtualFile inputFile in inputFiles)
		{
			num += ComputeAudioStreamLength(inputFile.FileInputStream, AudioConversionSettings.PauseDurationInSeconds);
		}
		num2 = num;
		try
		{
			foreach (IVirtualFile inputFile2 in inputFiles)
			{
				if (TaskCanceled(asyncOp))
				{
					break;
				}
				IVirtualFile outputFile = ((inputFiles.Count != 1) ? VirtualFileFactory.createVirtualFile(Path.Combine(outputPath, Path.GetFileName(Path.ChangeExtension(inputFile2.VirtualName, ".wav")))) : VirtualFileFactory.createVirtualFile(outputPath));
				num2 = ConvertStream(inputFile2, outputFile, num2, num, asyncOp);
			}
		}
		catch (Exception ex)
		{
			exception = ex;
		}
		ReportCompletion(outputPath, exception, asyncOp);
	}

	private long ComputeAudioStreamLength(System.IO.Stream AudioStream, short NumberOfSecondToSubtrack)
	{
		return AudioStream.Length - AudioConversionSettings.NumberOfChannels * AudioConversionSettings.SamplingRate * (AudioConversionSettings.BitsPerSample / 8) * NumberOfSecondToSubtrack;
	}

	private void GenerateWaveHeader(BinaryReader InputFileReader, BinaryWriter OutputFileWriter, out long BytesToWrite)
	{
		BytesToWrite = ComputeAudioStreamLength(InputFileReader.BaseStream, AudioConversionSettings.PauseDurationInSeconds);
		CanonicalWaveHeader canonicalWaveHeader = new CanonicalWaveHeader(AudioConversionSettings.NumberOfChannels, AudioConversionSettings.SamplingRate, AudioConversionSettings.BitsPerSample, (int)BytesToWrite);
		OutputFileWriter.Write(canonicalWaveHeader.ToByteArray());
	}

	private long ConvertStream(IVirtualFile InputFile, IVirtualFile OutputFile, long TotalNumberOfBytesRemainingToWrite, long TotalNumberOfBytesToWrite, AsyncOperation asyncOp)
	{
		int num = 0;
		int num2 = 0;
		long num3 = 0L;
		long BytesToWrite = 0L;
		using (BinaryReader binaryReader = new BinaryReader(InputFile.FileInputStream))
		{
			using BinaryWriter binaryWriter = new BinaryWriter(OutputFile.FileOutputStream);
			GenerateWaveHeader(binaryReader, binaryWriter, out BytesToWrite);
			num3 = BytesToWrite;
			while (num3 > 0 && !TaskCanceled(asyncOp))
			{
				byte[] array = ((num3 <= BUFFER_SIZE) ? binaryReader.ReadBytes((int)num3) : binaryReader.ReadBytes(BUFFER_SIZE));
				binaryWriter.Write(array);
				num3 -= array.Length;
				TotalNumberOfBytesRemainingToWrite -= array.Length;
				num = (int)((double)(BytesToWrite - num3) / (double)BytesToWrite * 100.0);
				num2 = (int)((double)(TotalNumberOfBytesToWrite - TotalNumberOfBytesRemainingToWrite) / (double)TotalNumberOfBytesToWrite * 100.0);
				UserProcessProgressChangedEventArgs e = new UserProcessProgressChangedEventArgs(InputFile.VirtualName, OutputFile.OriginalFileName, num, num2, asyncOp.UserSuppliedState);
				ReportProgress(e, asyncOp);
			}
		}
		if (num3 != 0 || TaskCanceled(asyncOp))
		{
			try
			{
				File.Delete(OutputFile.OriginalFileName);
			}
			catch (Exception ex)
			{
				UserProcessBase.logger.ErrorFormat("无法删除文件{0}: {1}", OutputFile, ex.Message);
			}
		}
		return TotalNumberOfBytesRemainingToWrite;
	}
}
