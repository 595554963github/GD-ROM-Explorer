using System;
using System.Collections.Generic;
using System.Linq;
using ImageReader.ISO9660.DirectoryRecords;
using ImageReader.Stream;
using SEGATools.Binary;
using SEGATools.Encrypt;

namespace SEGATools.DiscFileSystem;

internal sealed class DiscFileSystem : IDiscFileSystem
{
	private readonly Dictionary<object, List<SEGALibrary>> FileLibraries;

	public List<IDiscSession> Sessions { get; private set; }

	public string FileName { get; private set; }

	public bool CanExtractData { get; private set; }

	public bool CanBeExportedToCueSheet { get; private set; }

	public bool CanBeExportedToGdi { get; private set; }

	public string DiscName { get; set; }

	public DirectoryRecord MainBinary { get; set; }

	public DiscImageType DiscType { get; set; }

	public List<IDiscTrack> AllTracks
	{
		get
		{
			List<IDiscTrack> allTracks = new List<IDiscTrack>();
			Sessions.ForEach(delegate(IDiscSession session)
			{
				allTracks.AddRange(session.Tracks);
			});
			return allTracks.OrderBy((IDiscTrack track) => track.LogicalBlockAddress).ToList();
		}
	}

	public DESKey NaomiDESKey { get; set; }

	internal DiscFileSystem(string filename, List<IDiscSession> sessions)
		: this(filename, sessions, supportDataExtraction: false, supportCueSheet: false, supportGdiExport: false)
	{
	}

	internal DiscFileSystem(string filename, List<IDiscSession> sessions, bool supportDataExtraction)
		: this(filename, sessions, supportDataExtraction, supportCueSheet: false, supportGdiExport: false)
	{
	}

	internal DiscFileSystem(string filename, List<IDiscSession> sessions, bool supportDataExtraction, bool supportCueSheet)
		: this(filename, sessions, supportDataExtraction, supportCueSheet, supportGdiExport: false)
	{
	}

	internal DiscFileSystem(string filename, List<IDiscSession> sessions, bool supportDataExtraction, bool supportCueSheet, bool supportGdiExport)
	{
		FileName = filename;
		DiscName = "N/A";
		Action<IDiscSession> action = delegate(IDiscSession discSession)
		{
			discSession.Disc = this;
		};
		sessions.ForEach(action);
		Sessions = sessions.OrderBy((IDiscSession session) => session.Index).ToList();
		DiscType = DiscImageType.Unknown;
		CanExtractData = supportDataExtraction;
		CanBeExportedToCueSheet = supportCueSheet;
		CanBeExportedToGdi = supportGdiExport;
		FileLibraries = new Dictionary<object, List<SEGALibrary>>();
	}

	public IDiscTrack GetTrackForLogicalBlockAddress(long lba)
	{
		return AllTracks.LastOrDefault((IDiscTrack track) => track.LogicalBlockAddress <= lba);
	}

	public DiscSectorStream GetDiscStreamForDirectoryRecord(DirectoryRecord directoryRecord)
	{
		IDiscTrack trackForLogicalBlockAddress = GetTrackForLogicalBlockAddress(directoryRecord.Extent);
		if (trackForLogicalBlockAddress == null || directoryRecord.IsDirectory)
		{
			return null;
		}
		return new DiscSectorStream(trackForLogicalBlockAddress.FileInputStream, trackForLogicalBlockAddress.TrackSector, directoryRecord.Extent - trackForLogicalBlockAddress.LogicalBlockAddress, directoryRecord.ExtentSize, autoReleaseSource: true);
	}

	public void RegisterLibraries(object file, List<SEGALibrary> Libraries)
	{
		FileLibraries[file] = Libraries;
	}

	public List<SEGALibrary> GetSEGALibraries(object file)
	{
		if (!FileLibraries.Keys.Contains(file))
		{
			return null;
		}
		return FileLibraries[file];
	}

	public void Close()
	{
		MainBinary = null;
		if (Sessions == null)
		{
			return;
		}
		foreach (IDiscSession session in Sessions)
		{
			session.Close();
		}
		Sessions.Clear();
		Sessions = null;
	}
}
