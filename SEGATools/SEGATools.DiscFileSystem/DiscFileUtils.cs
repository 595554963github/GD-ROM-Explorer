using ImageReader.DiscSectors;

namespace SEGATools.DiscFileSystem;

public class DiscFileUtils
{
	public static string GetExtensionForDiscTrack(IDiscTrack DiscTrack)
	{
		if (DiscTrack.TrackData == TrackModeType.Audio)
		{
			return ".raw";
		}
		if (DiscTrack.TrackSector is ISO9660Sector)
		{
			return ".iso";
		}
		return ".bin";
	}
}
