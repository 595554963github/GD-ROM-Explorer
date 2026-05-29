using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using ImageReader.DiscSectors;
using ImageReader.Stream;
using SEGATools.Binary;
using SEGATools.Disc;
using SEGATools.DiscFileSystem;
using SEGATools.UserProcess;

namespace SEGATools.GDEmu;

public class GDEmuConverter : UserProcessBase
{

	private static readonly int OutputFileStreamBuffer = 524288;

	private static readonly string FileConflictQuestionTitle = "GDEmuExporterFileConflictQuestionTitle";

	private static readonly string FileConflictQuestionContent = "GDEmuExporterFileConflictQuestionContent";

	private static readonly string BinaryPatcherHint = "GDEmuExporterBinaryPatcherHint";

	private static readonly string DiscSectorEncoderHint = "GDEmuExporterDiscSectorEncoderHint";

	private BinaryPatcher binaryPatcher = new BinaryPatcher();

	private DiscSectorEncoder discSectorEncoder = new DiscSectorEncoder();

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

	public GDEmuConverter()
	{
	}

	public GDEmuConverter(IContainer container)
		: base(container)
	{
	}

	public void ConvertAsync(IDiscFileSystem GDIImageFile, GDEmuExportOptions ExportOptions, object taskId)
	{
		AsyncOperation asyncOp = CreateAsyncOperation(taskId);
		var img = GDIImageFile; var opts = ExportOptions;
		System.Threading.Tasks.Task.Run(() => FileConverterWorker(img, opts, asyncOp));
	}

	private void FileConverterWorker(IDiscFileSystem GDIImageFile, GDEmuExportOptions ExportOption, AsyncOperation asyncOp)
	{
		Exception ex = null;
		HashSet<DiscTrackCopyInfo> trackOutputFiles = GetTrackOutputFiles(GDIImageFile, ExportOption);
		List<string> list = new List<string>();
		CheckForFileConflict(ExportOption, trackOutputFiles, asyncOp);
		if (TaskCanceled(asyncOp))
		{
			DoExtractionCleanupIfNeeded(list.ToArray(), ex, asyncOp);
			ReportCompletion(ExportOption.OutputPath, ex, asyncOp);
			return;
		}
		long requiredSpaceInBytes = ComputeRequiredSpaceInBytes(trackOutputFiles);
		long num = ComputeNumberOfBytesToExtract(trackOutputFiles);
		long totalNumberOfBytesRemaining = num;
		try
		{
			CheckForEnoughFreeDiscSpace(requiredSpaceInBytes, ExportOption.OutputPath);
			GDICreator.CreateGDIFile(GDIImageFile.AllTracks, ExportOption.GetOutputGDIFilePath());
			list.Add(ExportOption.GetOutputGDIFilePath());
			foreach (DiscTrackCopyInfo item in trackOutputFiles)
			{
				if (!TaskCanceled(asyncOp))
				{
					list.Add(item.DestinationTrack.FileName);
					totalNumberOfBytesRemaining = CopyTrack(item, num, totalNumberOfBytesRemaining, asyncOp);
					continue;
				}
				break;
			}
			if (!TaskCanceled(asyncOp))
			{
				ApplyExportPatches(GDIImageFile, ExportOption, trackOutputFiles, asyncOp);
			}
		}
		catch (Exception ex2)
		{
			ex = ex2;
			UserProcessBase.logger.ErrorFormat("无法复制轨道:{0}", ex);
		}
		DoExtractionCleanupIfNeeded(list.ToArray(), ex, asyncOp);
		ReportCompletion(ExportOption.OutputPath, ex, asyncOp);
	}

	private long ComputeNumberOfBytesToExtract(HashSet<DiscTrackCopyInfo> tracks)
	{
		long num = 0L;
		foreach (DiscTrackCopyInfo track in tracks)
		{
			num += track.SourceTrack.Length;
		}
		return num;
	}

	private long ComputeRequiredSpaceInBytes(HashSet<DiscTrackCopyInfo> tracks)
	{
		long num = 0L;
		foreach (DiscTrackCopyInfo track in tracks)
		{
			FileInfo fileInfo = new FileInfo(track.DestinationTrack.FileName);
			num += track.SourceTrack.Length;
			if (fileInfo.Exists)
			{
				num -= fileInfo.Length;
			}
		}
		return num;
	}

	private void CheckForEnoughFreeDiscSpace(long requiredSpaceInBytes, string outputPath)
	{
		if (requiredSpaceInBytes > new DriveInfo(outputPath.Substring(0, 3)).AvailableFreeSpace)
		{
			UserProcessBase.logger.ErrorFormat("提取需要驱动器{1}中{0}字节的可用磁盘空间", requiredSpaceInBytes, outputPath.Substring(0, 3));
			throw new IOException("没有足够的可用磁盘空间!");
		}
	}

	private void CheckForFileConflict(GDEmuExportOptions exportOptions, HashSet<DiscTrackCopyInfo> inputFiles, AsyncOperation asyncOp)
	{
		List<string> list = new List<string>();
		if (File.Exists(exportOptions.GetOutputGDIFilePath()))
		{
			list.Add(exportOptions.GetOutputGDIFilePath());
		}
		foreach (DiscTrackCopyInfo inputFile in inputFiles)
		{
			if (File.Exists(inputFile.DestinationTrack.FileName))
			{
				list.Add(inputFile.DestinationTrack.FileName);
			}
		}
		if (list.Count != 0)
		{
			AskForUserConsent(GetNotifyFileConflictEventArgs(list.ToArray(), asyncOp), asyncOp);
		}
	}

	private long CopyTrack(DiscTrackCopyInfo track, long totalNumberOfBytesToExtract, long totalNumberOfBytesRemaining, AsyncOperation asyncOp)
	{
		using (System.IO.Stream stream = track.SourceTrack.FileInputStream)
		{
			using System.IO.Stream stream2 = track.DestinationTrack.FileOutputStream;
			long num = stream.Length;
			byte[] array = new byte[OutputFileStreamBuffer];
			int num2 = 0;
			while (num > 0 && !TaskCanceled(asyncOp))
			{
				num2 = stream.Read(array, 0, array.Length);
				num -= num2;
				totalNumberOfBytesRemaining -= num2;
				stream2.Write(array, 0, num2);
				UserProcessProgressChangedEventArgs e = CreateProgressChangedEventArgs(track.SourceTrack.FileName, track.DestinationTrack.FileName, stream.Length, num, totalNumberOfBytesToExtract, totalNumberOfBytesRemaining, asyncOp);
				ReportProgress(e, asyncOp);
			}
		}
		return totalNumberOfBytesRemaining;
	}

	private void ApplyExportPatches(IDiscFileSystem GDIImageFile, GDEmuExportOptions ExportOption, HashSet<DiscTrackCopyInfo> OutputTrackFiles, AsyncOperation asyncOp)
	{
		if (!ExportOption.ForceVGA && !ExportOption.RegionFree)
		{
			UserProcessBase.logger.Info("没有补丁可以应用");
			return;
		}
		UpdateViewForBinaryPatcherStep(asyncOp);
		if (ExportOption.ForceVGA)
		{
			ApplyVGAPatch(OutputTrackFiles, asyncOp);
		}
		if (ExportOption.RegionFree)
		{
			ApplyRegionFreePatch(OutputTrackFiles, asyncOp);
		}
		if (!TaskCanceled(asyncOp))
		{
			CorrectModifiedSectors(OutputTrackFiles, asyncOp);
		}
	}

	private void CorrectModifiedSectors(HashSet<DiscTrackCopyInfo> tracks, AsyncOperation asyncOp)
	{
		UpdateViewForDiscSectorEncoderStep(asyncOp);
		IEnumerable<DiscTrackCopyInfo> enumerable = tracks.Where((DiscTrackCopyInfo track) => track.SourceTrack.TrackData == TrackModeType.Data && (object)track.SourceTrack.TrackSector.GetType() == typeof(CDROMMode1RawSector));
		foreach (DiscTrackCopyInfo item in enumerable)
		{
			ReportPatchOrErrorDataEncoderProgress(item, asyncOp);
			if (!TaskCanceled(asyncOp))
			{
				using (System.IO.Stream stream = item.DestinationTrack.FileOutputStream)
				{
					discSectorEncoder.EncodeMode1Sectors(stream, item.ModifiedSectors);
				}
				continue;
			}
			break;
		}
	}

	private void ApplyPatches(DiscTrackCopyInfo track, BinaryPatch[] patches)
	{
		using (DiscSectorStream stream = new DiscSectorStream(track.DestinationTrack.FileOutputStream, track.DestinationTrack.TrackSector))
		{
			binaryPatcher.ApplyPatches(stream, patches);
		}
		track.AddPatches(patches);
	}

	private void ApplyVGAPatch(HashSet<DiscTrackCopyInfo> OutputTrackFiles, AsyncOperation asyncOp)
	{
		DiscTrackCopyInfo discTrackCopyInfo = OutputTrackFiles.First((DiscTrackCopyInfo track) => track.SourceTrack.Index == 1);
		UserProcessBase.logger.InfoFormat("Applying VGA flag patches on {0}", discTrackCopyInfo);
		ReportPatchOrErrorDataEncoderProgress(discTrackCopyInfo, asyncOp);
		ApplyPatches(discTrackCopyInfo, InitialProgramPatches.VGAFlagPatchesForTrack1);
		discTrackCopyInfo = OutputTrackFiles.First((DiscTrackCopyInfo track) => track.SourceTrack.Index == 3);
		UserProcessBase.logger.InfoFormat("Applying VGA flag patches on {0}", discTrackCopyInfo);
		ReportPatchOrErrorDataEncoderProgress(discTrackCopyInfo, asyncOp);
		ApplyPatches(discTrackCopyInfo, InitialProgramPatches.VGAFlagPatchesForTrack3);
	}

	private void ApplyRegionFreePatch(HashSet<DiscTrackCopyInfo> OutputTrackFiles, AsyncOperation asyncOp)
	{
		DiscTrackCopyInfo discTrackCopyInfo = OutputTrackFiles.First((DiscTrackCopyInfo track) => track.SourceTrack.Index == 1);
		UserProcessBase.logger.InfoFormat("Applying region free patches on {0}", discTrackCopyInfo);
		ReportPatchOrErrorDataEncoderProgress(discTrackCopyInfo, asyncOp);
		ApplyPatches(discTrackCopyInfo, InitialProgramPatches.RegionFreePatchesForTrack1);
		discTrackCopyInfo = OutputTrackFiles.First((DiscTrackCopyInfo track) => track.SourceTrack.Index == 3);
		UserProcessBase.logger.InfoFormat("Applying region free patches on {0}", discTrackCopyInfo);
		ReportPatchOrErrorDataEncoderProgress(discTrackCopyInfo, asyncOp);
		ApplyPatches(discTrackCopyInfo, InitialProgramPatches.RegionFreePatchesForTrack3);
	}

	private HashSet<DiscTrackCopyInfo> GetTrackOutputFiles(IDiscFileSystem GDIImageFile, GDEmuExportOptions ExportOption)
	{
		HashSet<DiscTrackCopyInfo> hashSet = new HashSet<DiscTrackCopyInfo>();
		foreach (IDiscTrack allTrack in GDIImageFile.AllTracks)
		{
			string newFileName = Path.Combine(ExportOption.OutputPath, allTrack.VirtualName);
			hashSet.Add(DiscTrackCopyInfo.CreateFrom(allTrack, newFileName));
		}
		return hashSet;
	}

	private void DoExtractionCleanupIfNeeded(string[] fileToDelete, Exception exception, AsyncOperation asyncOp)
	{
		if (!TaskCanceled(asyncOp) && exception == null)
		{
			return;
		}
		foreach (string text in fileToDelete)
		{
			if (File.Exists(text))
			{
				try
				{
					File.Delete(text);
				}
				catch (Exception ex)
				{
					UserProcessBase.logger.ErrorFormat("无法删除文件{0}: {1}", text, ex.Message);
				}
			}
		}
	}

	private static UserProcessProgressChangedEventArgs CreateProgressChangedEventArgs(string input, string output, long numberOfBytesToExtract, long remainingBytesToExtract, long totalNumberOfBytesToExtract, long totalNumberOfBytesRemaining, AsyncOperation asyncOp)
	{
		int progressPercentage = (int)((double)(numberOfBytesToExtract - remainingBytesToExtract) / (double)numberOfBytesToExtract * 100.0);
		int totalProgressPercentage = (int)((double)(totalNumberOfBytesToExtract - totalNumberOfBytesRemaining) / (double)totalNumberOfBytesToExtract * 100.0);
		return new UserProcessProgressChangedEventArgs(input, output, progressPercentage, totalProgressPercentage, asyncOp.UserSuppliedState);
	}

	private static UserProcessWaitingForUserConsentEventArgs GetNotifyFileConflictEventArgs(string[] files, AsyncOperation asyncOp)
	{
		return new UserProcessWaitingForUserConsentFileConflictEventArgs(FileConflictQuestionTitle, FileConflictQuestionContent, files, asyncOp);
	}

	private void ReportPatchOrErrorDataEncoderProgress(DiscTrackCopyInfo track, AsyncOperation asyncOp)
	{
		UserProcessProgressChangedEventArgs e = new UserProcessProgressChangedEventArgs(track.SourceTrack.FileName, track.DestinationTrack.FileName, 100, 100, asyncOp.UserSuppliedState);
		ReportProgress(e, asyncOp);
	}

	private void UpdateViewForBinaryPatcherStep(AsyncOperation asyncOp)
	{
		UserProcessUpdateUIViewEventArgs e = UserProcessUpdateUIViewEventArgs.OneProgressBarWithoutPercentage(BinaryPatcherHint, showInputText: false);
		UpdateUIView(e, asyncOp);
	}

	private void UpdateViewForDiscSectorEncoderStep(AsyncOperation asyncOp)
	{
		UserProcessUpdateUIViewEventArgs e = UserProcessUpdateUIViewEventArgs.OneProgressBarWithoutPercentage(DiscSectorEncoderHint, showInputText: false);
		UpdateUIView(e, asyncOp);
	}
}
