using System.Collections.Generic;
using System.Linq;

namespace SEGATools.Security;

public class InitialProgramToc
{
	public InitialProgramTrackInfo FirstTrack => Tracks.Aggregate((InitialProgramTrackInfo a, InitialProgramTrackInfo b) => (a.Index > b.Index) ? b : a);

	public InitialProgramTrackInfo LastTrack => Tracks.Aggregate((InitialProgramTrackInfo a, InitialProgramTrackInfo b) => (a.Index <= b.Index) ? b : a);

	public bool HasSplitedDataTracks
	{
		get
		{
			if (FirstTrack != null && LastTrack != null)
			{
				return FirstTrack.Index != LastTrack.Index;
			}
			return false;
		}
	}

	public List<InitialProgramTrackInfo> Tracks { get; private set; }

	internal InitialProgramToc(InitialProgramTrackInfo[] tracks)
	{
		Tracks = tracks.OrderBy((InitialProgramTrackInfo track) => track.Index).ToList();
	}
}
