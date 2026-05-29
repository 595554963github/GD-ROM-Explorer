using System.Collections.Generic;
using ImageReader.ISO9660.DirectoryRecords;
using ImageReader.ISO9660.VolumeDescriptors;
using SEGATools.Security;

namespace SEGATools.DiscFileSystem;

public interface IDiscSession
{
	List<IDiscTrack> Tracks { get; }

	List<IDiscTrack> DataTracks { get; }

	IDiscTrack FirstDataTrack { get; }

	IDiscTrack LastDataTrack { get; }

	List<IDiscTrack> AudioTracks { get; }

	int Index { get; }

	string Name { get; }

	DirectoryRecord MainBinary { get; set; }

	InitialProgram BootStrap { get; set; }

	PrimaryVolumeDescriptor PrimaryVolumeDescriptor { get; set; }

	DirectoryRecord RootDirectoryRecord { get; set; }

	IDiscFileSystem Disc { get; set; }

	void Close();
}
