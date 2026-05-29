using System;
using ImageReader.DiscSectors;
using SEGATools.VirtualFile;

namespace SEGATools.DiscFileSystem;

public interface IDiscTrack : IVirtualFile, IDisposable
{
	string FileName { get; }

	string Name { get; }

	int Index { get; }

	long Length { get; }

	uint LogicalBlockAddress { get; }

	long Offset { get; }

	TrackModeType TrackData { get; }

	IDiscSector TrackSector { get; }

	IDiscSession Session { get; set; }

	void Close();
}
