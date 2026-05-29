using System.Collections.Generic;
using System.Linq;
using ImageReader.ISO9660.DirectoryRecords;
using ImageReader.ISO9660.VolumeDescriptors;
using SEGATools.Security;

namespace SEGATools.DiscFileSystem;

internal sealed class DiscSession : IDiscSession
{
	public static readonly string DEFAULT_SESSION_NAME_WITH_FORMAT = "会话{0}";

	private readonly string name;

	private int index;

	private InitialProgram ip;

	private IDiscFileSystem disc;

	private DirectoryRecord mainBinary;

	private PrimaryVolumeDescriptor primaryVolumeDescriptor;

	private DirectoryRecord rootDirectoryRecord;

	private List<IDiscTrack> tracks;

	public List<IDiscTrack> Tracks => tracks.ToList();

	public List<IDiscTrack> DataTracks => tracks.FindAll((IDiscTrack track) => track.TrackData == TrackModeType.Data);

	public IDiscTrack FirstDataTrack
	{
		get
		{
			List<IDiscTrack> list = tracks.FindAll((IDiscTrack track) => track.TrackData == TrackModeType.Data);
			if (list.Count <= 0)
			{
				return null;
			}
			return list.OrderBy((IDiscTrack track) => track.Index).First();
		}
	}

	public IDiscTrack LastDataTrack
	{
		get
		{
			List<IDiscTrack> list = tracks.FindAll((IDiscTrack track) => track.TrackData == TrackModeType.Data);
			if (list.Count <= 0)
			{
				return null;
			}
			return list.OrderBy((IDiscTrack track) => track.Index).Last();
		}
	}

	public List<IDiscTrack> AudioTracks => tracks.FindAll((IDiscTrack track) => track.TrackData == TrackModeType.Audio);

	public int Index => index;

	public string Name => name;

	public DirectoryRecord MainBinary
	{
		get
		{
			return mainBinary;
		}
		set
		{
			mainBinary = value;
		}
	}

	public DirectoryRecord RootDirectoryRecord
	{
		get
		{
			return rootDirectoryRecord;
		}
		set
		{
			rootDirectoryRecord = value;
		}
	}

	public InitialProgram BootStrap
	{
		get
		{
			return ip;
		}
		set
		{
			ip = value;
		}
	}

	public PrimaryVolumeDescriptor PrimaryVolumeDescriptor
	{
		get
		{
			return primaryVolumeDescriptor;
		}
		set
		{
			primaryVolumeDescriptor = value;
		}
	}

	public IDiscFileSystem Disc
	{
		get
		{
			return disc;
		}
		set
		{
			disc = value;
		}
	}

	public DiscSession(int index, string name, List<IDiscTrack> tracks)
	{
		this.index = index;
		this.name = name;
		this.tracks = tracks.OrderBy((IDiscTrack track) => track.LogicalBlockAddress).ToList();
		this.tracks.ForEach(delegate(IDiscTrack track)
		{
			track.Session = this;
		});
	}

	public void Close()
	{
		ip = null;
		mainBinary = null;
		rootDirectoryRecord = null;
		primaryVolumeDescriptor = null;
		if (tracks != null)
		{
			foreach (IDiscTrack track in tracks)
			{
				track.Close();
			}
			tracks.Clear();
			tracks = null;
		}
		disc = null;
	}
}
