using System.Collections.Generic;
using System.IO;
using System.Linq;
using SEGATools.DiscFileSystem;

namespace SEGATools.GDEmu;

public class GDICreator
{
	public static void CreateGDIFile(List<IDiscTrack> Tracks, string OutputGDIFile)
	{
		List<IDiscTrack> list = Tracks.OrderBy((IDiscTrack track) => track.LogicalBlockAddress).ToList();
		using StreamWriter streamWriter = new StreamWriter(OutputGDIFile);
		streamWriter.WriteLine(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			IDiscTrack discTrack = list[i];
			streamWriter.WriteLine("{0} {1} {2} {3} {4} {5}", i + 1, discTrack.LogicalBlockAddress, (short)discTrack.TrackData, discTrack.TrackSector.Size, discTrack.VirtualName, discTrack.Offset);
		}
	}
}
