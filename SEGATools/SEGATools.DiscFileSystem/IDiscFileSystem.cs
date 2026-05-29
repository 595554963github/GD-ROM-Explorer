using System.Collections.Generic;
using ImageReader.ISO9660.DirectoryRecords;
using ImageReader.Stream;
using SEGATools.Binary;
using SEGATools.Encrypt;

namespace SEGATools.DiscFileSystem;

public interface IDiscFileSystem
{
	bool CanExtractData { get; }

	bool CanBeExportedToCueSheet { get; }

	bool CanBeExportedToGdi { get; }

	List<IDiscSession> Sessions { get; }

	string FileName { get; }

	string DiscName { get; set; }

	DirectoryRecord MainBinary { get; set; }

	DiscImageType DiscType { get; set; }

	List<IDiscTrack> AllTracks { get; }

	DESKey NaomiDESKey { get; set; }

	DiscSectorStream GetDiscStreamForDirectoryRecord(DirectoryRecord directoryRecord);

	void RegisterLibraries(object file, List<SEGALibrary> Libraries);

	List<SEGALibrary> GetSEGALibraries(object file);

	void Close();
}
