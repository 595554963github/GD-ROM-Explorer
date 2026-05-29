using System;
using System.IO;
using ImageReader.DiscSectors;
using SEGATools.Stream;
using SEGATools.VirtualFile;

namespace SEGATools.DiscFileSystem;

internal sealed class DiscTrack : IDiscTrack, IVirtualFile, IDisposable
{
	private static readonly Logger.ILog logger = Logger.CreateLog();

	private bool disposed;

	public string FileName { get; private set; }

	public string Name => $"Track {Index:00}";

	public int Index { get; private set; }

	public uint LogicalBlockAddress { get; private set; }

	public long Length { get; private set; }

	public long Offset { get; private set; }

	public TrackModeType TrackData { get; private set; }

	public IDiscSector TrackSector { get; private set; }

	public IDiscSession Session { get; set; }

	public System.IO.Stream FileInputStream => new SubStream(File.Open(FileName, FileMode.Open, FileAccess.Read, FileShare.Read), Offset, Length, autoReleaseSource: true);

	public string OriginalFileName { get; set; }

	public System.IO.Stream FileOutputStream => new SubStream(File.Open(FileName, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read), Offset, Length, autoReleaseSource: true);

	public string VirtualName => Path.ChangeExtension($"track{Index:00}", DiscFileUtils.GetExtensionForDiscTrack(this));

	public static IDiscTrack CreateCopyFrom(IDiscTrack source, string newFileName)
	{
		return new DiscTrack(newFileName, source.Offset, source.Length, source.LogicalBlockAddress, source.Index, source.TrackData, source.TrackSector);
	}

	internal DiscTrack(string fileName, long offset, long length, uint logicalBlockAdress, int index, TrackModeType trackData, IDiscSector trackSector)
	{
		disposed = false;
		LogicalBlockAddress = logicalBlockAdress;
		FileName = Path.GetFullPath(fileName);
		OriginalFileName = fileName;
		Index = index;
		TrackData = trackData;
		Offset = offset;
		Length = length;
		TrackSector = trackSector;
	}

	public void Close()
	{
		Session = null;
	}

	public override string ToString()
	{
		return Name;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing)
			{
				Close();
			}
			disposed = true;
		}
	}
}
