using System.Collections.Generic;
using System.IO;
using System.Linq;
using SEGATools.DiscFileSystem;
using SEGATools.Security;

namespace GDRomExplorer.ImageFileFormat.GDI;

internal class GDIFileSystemValidator : IGDIFileSystemValidator
{
	private static readonly int TRACK_MINIMUM_SIZE_IN_SECTORS = 300;

	private IInitialProgramProvider IpProvider;

	public GDIFileSystemValidator(IInitialProgramProvider IpProvider)
	{
		this.IpProvider = IpProvider;
	}

	public void CheckDiscFileSystem(IDiscFileSystem disc)
	{
		IDiscSession val = disc.Sessions[0];
		IDiscSession val2 = disc.Sessions[1];
		InitialProgram initialProgram = IpProvider.GetInitialProgram(val2.FirstDataTrack);
		CheckInitialProgramAndHighDensityTracksMatch(initialProgram, val2);
		CheckInitialProgramAndHighDensitySizesMatch(initialProgram, val2);
		List<IDiscTrack> tracks = val.Tracks.Concat(val2.Tracks).ToList();
		CheckTrackIndexesAreConsecutive(tracks);
		CheckTrackGapAndOverlap(tracks);
	}

	public void CheckDiscTrackSize(IDiscTrack track)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (track.Length % track.TrackSector.Size != 0 || track.Length / track.TrackSector.Size < TRACK_MINIMUM_SIZE_IN_SECTORS)
		{
			throw new DiscFormatException($"Invalid track size: {Path.GetFileName(track.FileName)} must be at least {TRACK_MINIMUM_SIZE_IN_SECTORS} bytes long and its size must a multiple of {track.TrackSector.Size}.");
		}
	}

	private void CheckTrackIndexesAreConsecutive(IList<IDiscTrack> tracks)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		IDiscTrack val = null;
		foreach (IDiscTrack track in tracks)
		{
			if (val != null && val.Index + 1 != track.Index)
			{
				throw new DiscFormatException($"Track indexes are not consecutive: track with index {track.Index} is missing");
			}
			val = track;
		}
	}

	private void CheckTrackGapAndOverlap(IList<IDiscTrack> tracks)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		IDiscTrack val = null;
		foreach (IDiscTrack track in tracks)
		{
			if (val != null)
			{
				long num = val.LogicalBlockAddress + val.Length / val.TrackSector.Size - 1;
				int num2 = ((val.TrackData != track.TrackData) ? 150 : 0);
				if (AreTracksOverlapping(num + num2, track.LogicalBlockAddress))
				{
					throw new DiscFormatException($"Tracks overlap detected: track {Path.GetFileName(val.FileName)} overlaps track {Path.GetFileName(track.FileName)}");
				}
				if (val.Session == track.Session && !AreTracksContinuous(num + num2, track.LogicalBlockAddress))
				{
					throw new DiscFormatException($"Gap between tracks: tracks {Path.GetFileName(val.FileName)} and {Path.GetFileName(track.FileName)} are not continuous");
				}
			}
			val = track;
		}
	}

	private void CheckInitialProgramAndHighDensityTracksMatch(InitialProgram initialProgram, IDiscSession highDensity)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		CheckInitialProgramAndHighDensityTrackCountsMatch(initialProgram, highDensity);
		for (int i = 0; i < initialProgram.TableOfContent.Tracks.Count; i++)
		{
			InitialProgramTrackInfo val = initialProgram.TableOfContent.Tracks[i];
			IDiscTrack val2 = highDensity.Tracks[i];
			long num = val2.Length / val2.TrackSector.Size;
			if (num != val.Size)
			{
				throw new DiscFormatException($"Invalid track size: {val2} must be {val.Size} sectors long");
			}
		}
	}

	private void CheckInitialProgramAndHighDensitySizesMatch(InitialProgram initialProgram, IDiscSession highDensity)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		long num = 0L;
		foreach (IDiscTrack track in highDensity.Tracks)
		{
			num += track.Length / track.TrackSector.Size;
		}
		long num2 = initialProgram.TableOfContent.Tracks.Sum((InitialProgramTrackInfo track) => track.Size);
		if (num != num2)
		{
			throw new DiscFormatException($"Invalid session size: the high density session must be {num2} sectors long");
		}
	}

	private void CheckInitialProgramAndHighDensityTrackCountsMatch(InitialProgram initialProgram, IDiscSession highDensity)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (initialProgram.TableOfContent == null)
		{
			throw new DiscFormatException("Invalid boot sector: the boot sector does not contain a valid TOC");
		}
		if (initialProgram.TableOfContent.Tracks.Count != highDensity.Tracks.Count)
		{
			throw new DiscFormatException($"Invalid number of tracks: the boot sector indicates {initialProgram.TableOfContent.Tracks.Count} tracks whereas the {highDensity.Name} contains {highDensity.Tracks.Count}");
		}
	}

	private bool AreTracksOverlapping(long firstTrackEndLBA, long secondTrackStartLBA)
	{
		return firstTrackEndLBA >= secondTrackStartLBA;
	}

	private bool AreTracksContinuous(long firstTrackEndLBA, long secondTrackStartLBA)
	{
		return firstTrackEndLBA + 1 == secondTrackStartLBA;
	}
}
