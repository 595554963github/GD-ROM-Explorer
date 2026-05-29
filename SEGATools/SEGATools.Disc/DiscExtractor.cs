using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using ImageReader.ISO9660.DirectoryRecords;
using ImageReader.Stream;
using SEGATools.DiscFileSystem;
using SEGATools.Security;
using SEGATools.UserProcess;

namespace SEGATools.Disc;

public class DiscExtractor : UserProcessBase
{


	private static readonly int OutputFileStreamBuffer = 524288;

	public IDiscFileSystem DiscFileSystem { get; set; }

	public event AsyncOperationProgressChangedEventHandler ExtractionProgressChanged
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

	public event AsyncOperationCompletedEventHandler ExtractionCompleted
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

	public DiscExtractor()
	{
	}

	public DiscExtractor(IContainer container)
		: base(container)
	{
	}

	public void ExtractPathsAsync(List<DirectoryRecord> directoryRecords, string outputPath, object taskId)
	{
		ExtractPathsAsync(directoryRecords, outputPath, null, taskId);
	}

	public void ExtractDirectoryRecordsAsync(DirectoryRecord directoryRecord, string outputPath, object taskId)
	{
		ExtractPathsAsync(directoryRecord, outputPath, null, taskId);
	}

	public void ExtractDiscTracksAsync(IDiscTrack track, string outputFileName, object taskId)
	{
		List<IDiscTrack> list = new List<IDiscTrack>();
		list.Add(track);
		ExtractDiscTracksAsync(list, outputFileName, taskId);
	}

	public void ExtractBootStrap(InitialProgram ip, string outputFilename)
	{
		if (ip == null)
		{
			throw new ArgumentNullException("ip");
		}
		if (string.IsNullOrEmpty(outputFilename))
		{
			throw new ArgumentNullException("outputFilename");
		}
		byte[] array;
		using (System.IO.Stream stream = ip.Stream)
		{
			array = new byte[stream.Length];
			using FileStream fileStream = new FileStream(outputFilename, FileMode.OpenOrCreate);
			stream.Read(array, 0, array.Length);
			fileStream.Write(array, 0, array.Length);
		}
		array = null;
	}

	private void ExtractPathsAsync(DirectoryRecord directoryRecord, string outputPath, SendOrPostCallback callBack, object taskId)
	{
		List<DirectoryRecord> list = new List<DirectoryRecord>();
		list.Add(directoryRecord);
		ExtractPathsAsync(list, outputPath, callBack, taskId);
	}

	private void ExtractPathsAsync(List<DirectoryRecord> directoryRecords, string outputPath, SendOrPostCallback callBack, object taskId)
	{
		AsyncOperation asyncOp = CreateAsyncOperation(taskId);
		var recs = directoryRecords; var path = outputPath;
		System.Threading.Tasks.Task.Run(() => FileExtractorWorker(recs, path, asyncOp));
	}

	private void ExtractDiscTracksAsync(List<IDiscTrack> tracks, string outputPath, object taskId)
	{
		AsyncOperation asyncOp = CreateAsyncOperation(taskId);
		var t = tracks; var path = outputPath;
		System.Threading.Tasks.Task.Run(() => TrackExtractorWorker(t, path, asyncOp));
	}

	private void FileExtractorWorker(List<DirectoryRecord> directoryRecords, string outputPath, AsyncOperation asyncOp)
	{
		string lastFileName = string.Empty;
		string text = string.Empty;
		Exception ex = null;
		long num = 0L;
		List<DirectoryRecord> list = new List<DirectoryRecord>();
		foreach (DirectoryRecord directoryRecord in directoryRecords)
		{
			num += directoryRecord.UsedSpace;
			list.Add(directoryRecord);
			list.AddRange(directoryRecord.GetAllSubDirectories());
		}
		list = list.Distinct().ToList();
		long num2 = num;
		string text2 = DirectoryRecord.FindCommonPathPrefix(directoryRecords);
		UserProcessBase.logger.DebugFormat("所有{0}文件的最长路径前缀是{1}", list.Count, text2);
		try
		{
			CheckForEnoughFreeDiscSpace(num, outputPath);
			foreach (DirectoryRecord item in list)
			{
				if (TaskCanceled(asyncOp))
				{
					break;
				}
				text = item.FullPath;
				string text3;
				if (list.Count == 1 && !item.IsDirectory)
				{
					text3 = outputPath;
				}
				else
				{
					if (!item.FullPath.StartsWith(text2))
					{
						throw new DiscExtractorException($"路径\"{item.FullPath}\"应该具有前缀\"{text2}\"");
					}
					string text4 = item.FullPath.Remove(0, text2.Length);
					if (Path.IsPathRooted(text4))
					{
						text4 = text4.Substring(1);
					}
					text3 = Path.Combine(outputPath, text4);
				}
				UserProcessBase.logger.DebugFormat("提取{0}到{1}", text, text3);
				if (item.IsDirectory)
				{
					UserProcessBase.logger.DebugFormat("创建输出目录{0}", text3);
					DirectoryInfo directoryInfo = new DirectoryInfo(text3);
					if (!directoryInfo.Exists)
					{
						Directory.CreateDirectory(directoryInfo.FullName);
						DateTime lastWriteTime = (directoryInfo.CreationTime = (item.RecordingDateTime.HasValue ? item.RecordingDateTime.Value : DateTime.Now));
						directoryInfo.LastWriteTime = lastWriteTime;
					}
				}
				else
				{
					lastFileName = text3;
					num2 = ExtractDirectoryRecord(item, text3, num, num2, asyncOp);
				}
			}
		}
		catch (Exception ex2)
		{
			ex = ex2;
			UserProcessBase.logger.ErrorFormat("无法提取数据:{0}", ex);
		}
		DoExtractionCleanupIfNeeded(lastFileName, num2, ex, asyncOp);
		ReportCompletion(text, ex, asyncOp);
	}

	private long ExtractDirectoryRecord(DirectoryRecord directoryRecord, string FileOutputPath, long totalNumberOfBytesToExtract, long totalNumberOfBytesRemaining, AsyncOperation asyncOp)
	{
		using (DiscSectorStream discSectorStream = DiscFileSystem.GetDiscStreamForDirectoryRecord(directoryRecord))
		{
			using FileStream fileStream = new FileStream(FileOutputPath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None, OutputFileStreamBuffer);
			long num = discSectorStream.Length;
			byte[] array = new byte[OutputFileStreamBuffer];
			int num2 = 0;
			while (num > 0 && !TaskCanceled(asyncOp))
			{
				num2 = discSectorStream.Read(array, 0, array.Length);
				num -= num2;
				totalNumberOfBytesRemaining -= num2;
				fileStream.Write(array, 0, num2);
				UserProcessProgressChangedEventArgs e = CreateProgressChangedEventArgs(directoryRecord.FullPath, FileOutputPath, discSectorStream.Length, num, totalNumberOfBytesToExtract, totalNumberOfBytesRemaining, asyncOp);
				ReportProgress(e, asyncOp);
			}
		}
		DateTime dateTime = (directoryRecord.RecordingDateTime.HasValue ? directoryRecord.RecordingDateTime.Value : DateTime.Now);
		File.SetCreationTime(FileOutputPath, dateTime);
		File.SetLastWriteTime(FileOutputPath, dateTime);
		return totalNumberOfBytesRemaining;
	}

	private void TrackExtractorWorker(List<IDiscTrack> tracks, string outputPath, AsyncOperation asyncOp)
	{
		Exception ex = null;
		string lastFileName = string.Empty;
		long num = ComputeNumberOfBytesToExtract(tracks);
		CheckForEnoughFreeDiscSpace(num, outputPath);
		long num2 = num;
		try
		{
			foreach (IDiscTrack track in tracks)
			{
				if (!TaskCanceled(asyncOp))
				{
					string text = ((tracks.Count > 1) ? Path.Combine(outputPath, Path.GetFileName(track.VirtualName)) : outputPath);
					lastFileName = text;
					num2 = ExtractDiscTrack(track, text, num, num2, asyncOp);
					continue;
				}
				break;
			}
		}
		catch (Exception ex2)
		{
			ex = ex2;
			UserProcessBase.logger.ErrorFormat("无法提取轨道:{0}", ex);
		}
		DoExtractionCleanupIfNeeded(lastFileName, num2, ex, asyncOp);
		ReportCompletion(outputPath, ex, asyncOp);
	}

	private long ExtractDiscTrack(IDiscTrack track, string outputFileName, long totalNumberOfBytesToExtract, long totalNumberOfBytesRemaining, AsyncOperation asyncOp)
	{
		using (System.IO.Stream stream = track.FileInputStream)
		{
			using FileStream fileStream = new FileStream(outputFileName, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None, OutputFileStreamBuffer);
			long num = stream.Length;
			byte[] array = new byte[OutputFileStreamBuffer];
			int num2 = 0;
			while (num > 0 && !TaskCanceled(asyncOp))
			{
				num2 = stream.Read(array, 0, array.Length);
				num -= num2;
				totalNumberOfBytesRemaining -= num2;
				fileStream.Write(array, 0, num2);
				UserProcessProgressChangedEventArgs e = CreateProgressChangedEventArgs(track.FileName, outputFileName, stream.Length, num, totalNumberOfBytesToExtract, totalNumberOfBytesRemaining, asyncOp);
				ReportProgress(e, asyncOp);
			}
		}
		return totalNumberOfBytesRemaining;
	}

	private long ComputeNumberOfBytesToExtract(List<IDiscTrack> tracks)
	{
		long num = 0L;
		foreach (IDiscTrack track in tracks)
		{
			num += track.FileInputStream.Length;
		}
		return num;
	}

	private void CheckForEnoughFreeDiscSpace(long requiredSpaceInBytes, string outputPath)
	{
		if (requiredSpaceInBytes > new DriveInfo(outputPath.Substring(0, 3)).AvailableFreeSpace)
		{
			UserProcessBase.logger.ErrorFormat("提取需要驱动器{1}中{0}字节的可用磁盘空间", requiredSpaceInBytes, outputPath.Substring(0, 3));
			throw new IOException("光盘没有足够的可用空间!");
		}
	}

	private UserProcessProgressChangedEventArgs CreateProgressChangedEventArgs(string input, string output, long numberOfBytesToExtract, long remainingBytesToExtract, long totalNumberOfBytesToExtract, long totalNumberOfBytesRemaining, AsyncOperation asyncOp)
	{
		int progressPercentage = (int)((double)(numberOfBytesToExtract - remainingBytesToExtract) / (double)numberOfBytesToExtract * 100.0);
		int totalProgressPercentage = (int)((double)(totalNumberOfBytesToExtract - totalNumberOfBytesRemaining) / (double)totalNumberOfBytesToExtract * 100.0);
		return new UserProcessProgressChangedEventArgs(input, output, progressPercentage, totalProgressPercentage, asyncOp.UserSuppliedState);
	}

	private void DoExtractionCleanupIfNeeded(string lastFileName, long remainingBytes, Exception exception, AsyncOperation asyncOp)
	{
		if ((TaskCanceled(asyncOp) || exception != null) && remainingBytes > 0 && File.Exists(lastFileName))
		{
			try
			{
				File.Delete(lastFileName);
			}
			catch (Exception ex)
			{
				UserProcessBase.logger.ErrorFormat("无法删除文件{0}: {1}", lastFileName, ex.Message);
			}
		}
	}
}
