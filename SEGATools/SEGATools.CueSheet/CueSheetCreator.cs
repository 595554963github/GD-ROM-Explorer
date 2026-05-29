using System;
using System.IO;
using System.Linq;
using ImageReader.DiscSectors;
using SEGATools.DiscFileSystem;

namespace SEGATools.CueSheet;

public class CueSheetCreator
{
	public static void CreateFromDiscSession(IDiscSession session, string FileName, string Title)
	{
		using StreamWriter streamWriter = new StreamWriter(FileName);
		streamWriter.WriteLine($"TITLE \"{Title.ToUpper()}\"\n");
		if (session.Tracks.Count == 0)
		{
			return;
		}
		foreach (IDiscTrack Track in session.Tracks)
		{
			streamWriter.WriteLine($"FILE \"{Path.GetFileName(Track.FileName)}\" BINARY");
			streamWriter.WriteLine($"TRACK {Track.Index:00} {GetCueSheetTrackModeFromTrack(Track)}");
			if (Track == session.Tracks[0])
			{
				streamWriter.WriteLine("PREGAP " + LogicalBlockAddressToMmSsFf(Track.LogicalBlockAddress));
			}
			streamWriter.WriteLine("INDEX 01 00:00:00");
			if (!IsTheLastTrack(Track, session) && IsPostGapRequired(Track, session.Tracks.First((IDiscTrack track) => track.Index == Track.Index + 1)))
			{
				streamWriter.WriteLine("POSTGAP 00:02:00");
			}
			streamWriter.WriteLine("");
		}
	}

	private static string LogicalBlockAddressToMmSsFf(uint lba)
	{
		uint num = lba / 75;
		uint num2 = num / 60;
		uint num3 = num % 60;
		uint num4 = lba - (num2 * 60 + num3) * 75;
		return $"{num2:00}:{num3:00}:{num4:00}";
	}

	private static string GetCueSheetTrackModeFromTrack(IDiscTrack Track)
	{
		if (Track.TrackData == TrackModeType.Audio)
		{
			return "AUDIO";
		}
		if (Track.TrackSector is ISO9660Sector)
		{
			return "MODE1/2048";
		}
		if (Track.TrackSector is CDROMMode1RawSector)
		{
			return "MODE1/2352";
		}
		throw new FormatException($"不支持轨道模式{Track}");
	}

	private static bool IsTheLastTrack(IDiscTrack Track, IDiscSession Session)
	{
		return Track.Index == Session.Tracks[Session.Tracks.Count - 1].Index;
	}

	private static bool IsPostGapRequired(IDiscTrack FirstTrack, IDiscTrack SecondTrack)
	{
		if (FirstTrack.Index + 1 != SecondTrack.Index)
		{
			return false;
		}
		return FirstTrack.TrackData != SecondTrack.TrackData;
	}
}
