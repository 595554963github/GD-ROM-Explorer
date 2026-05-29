using System;
using System.Collections.Generic;
using System.IO;
using ImageReader.DiscSectors;
using SEGATools.DiscFileSystem;

namespace GDRomExplorer.ImageFileFormat.CDI;

internal class CDITocConverter
{
	private static readonly int NUMBER_OF_SESSIONS_OFFSET = 0;

	private static readonly int TRACK_INFO_LENGTH = 58;

	private static readonly int TRACK_INFO_TRACK_PREGAP_OFFSET = 0;

	private static readonly int TRACK_INFO_TRACK_LENGTH_OFFSET = 4;

	private static readonly int TRACK_INFO_TRACK_MODE_OFFSET = 14;

	private static readonly int TRACK_INFO_TRACK_LBA_OFFSET = 30;

	private static readonly int TRACK_INFO_TRACK_TOTAL_LENGTH_OFFSET = 34;

	private static readonly int TRACK_INFO_TRACK_SECTOR_SIZE_OFFSET = 54;

	private static readonly byte[] TRACK_START_MARKER = new byte[10] { 0, 0, 1, 0, 0, 0, 255, 255, 255, 255 };

	private static readonly byte[] TRACK_END_MARKER = new byte[5] { 0, 255, 255, 255, 255 };

	internal static CDIToc ToCdiToc(CDIHeader cdiHeader, Stream imageStream, string imageFileName)
	{
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		CDIToc cDIToc = new CDIToc(cdiHeader);
		imageStream.Seek(cdiHeader.headerOffset, SeekOrigin.Begin);
		cDIToc.numberOfSessions = ReadNumberOfSessions(imageStream);
		cDIToc.numberOfTracks = new ushort[cDIToc.numberOfSessions];
		ushort num = 0;
		uint num2 = 0u;
		while (imageStream.Position < imageStream.Length && num < cDIToc.numberOfSessions)
		{
			cDIToc.numberOfTracks[num] = ReadNumberOfTracks(imageStream);
			ushort num3 = 0;
			List<IDiscTrack> list = new List<IDiscTrack>();
			byte[] array = new byte[4];
			while (num3 < cDIToc.numberOfTracks[num])
			{
				imageStream.Read(array, 0, array.Length);
				if (BitConverter.ToUInt32(array, 0) != 0)
				{
					imageStream.Seek(8L, SeekOrigin.Current);
				}
				if (!HasTrackStartMarkers(imageStream))
				{
					throw new DiscFormatException("Invalid start-of-track marker");
				}
				imageStream.Seek(4L, SeekOrigin.Current);
				int num4 = imageStream.ReadByte();
				imageStream.Seek(num4 + 1, SeekOrigin.Current);
				imageStream.Seek(10L, SeekOrigin.Current);
				imageStream.Read(array, 0, array.Length);
				uint num5 = BitConverter.ToUInt32(array, 0);
				if (num5 != 2)
				{
					throw new DiscFormatException($"Invalid marker: {num5}");
				}
				imageStream.Seek(4L, SeekOrigin.Current);
				if ((uint)cdiHeader.cdiVersion > 2147483653u)
				{
					imageStream.Read(array, 0, array.Length);
					num5 = BitConverter.ToUInt32(array, 0);
					if (num5 == 2147483648u)
					{
						imageStream.Seek(8L, SeekOrigin.Current);
					}
				}
				else
				{
					imageStream.Seek(4L, SeekOrigin.Current);
				}
				imageStream.Seek(2L, SeekOrigin.Current);
				uint totalLength;
				DiscTrack item = ReadTrackInfo(imageStream, imageFileName, num3, num2, out totalLength);
				list.Add((IDiscTrack)(object)item);
				num2 += totalLength;
				imageStream.Seek(25L, SeekOrigin.Current);
				imageStream.Seek(4L, SeekOrigin.Current);
				if ((uint)cdiHeader.cdiVersion > 2147483652u)
				{
					if (!CheckTrackEndMarkers(imageStream))
					{
						throw new DiscFormatException("Invalid end-of-track marker");
					}
					imageStream.Read(array, 0, array.Length);
					num5 = BitConverter.ToUInt32(array, 0);
					if (num5 == uint.MaxValue)
					{
						imageStream.Seek(78L, SeekOrigin.Current);
					}
				}
				num3++;
			}
			if (list.Count > 0)
			{
				cDIToc.sessions.Add((IDiscSession)new DiscSession(num + 1, string.Format(DiscSession.DEFAULT_SESSION_NAME_WITH_FORMAT, num + 1), list));
			}
			imageStream.Seek(12L, SeekOrigin.Current);
			if ((uint)cdiHeader.cdiVersion > 2147483652u)
			{
				imageStream.Seek(1L, SeekOrigin.Current);
			}
			num++;
		}
		return cDIToc;
	}

	private static ushort ReadNumberOfSessions(Stream imageStream)
	{
		byte[] array = new byte[2];
		imageStream.Read(array, 0, array.Length);
		return BitConverter.ToUInt16(array, NUMBER_OF_SESSIONS_OFFSET);
	}

	private static ushort ReadNumberOfTracks(Stream imageStream)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		byte[] array = new byte[2];
		imageStream.Read(array, 0, array.Length);
		ushort num = BitConverter.ToUInt16(array, 0);
		if (num > 99)
		{
			throw new DiscFormatException($"Too many tracks: maximum is 99, got {num}");
		}
		return num;
	}

	private static DiscTrack ReadTrackInfo(Stream imageStream, string imageFileName, ushort trackIndex, uint startOffset, out uint totalLength)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		byte[] array = new byte[TRACK_INFO_LENGTH];
		imageStream.Read(array, 0, array.Length);
		uint num = BitConverter.ToUInt32(array, TRACK_INFO_TRACK_PREGAP_OFFSET);
		uint num2 = BitConverter.ToUInt32(array, TRACK_INFO_TRACK_LENGTH_OFFSET);
		uint trackMode = BitConverter.ToUInt32(array, TRACK_INFO_TRACK_MODE_OFFSET);
		uint num3 = BitConverter.ToUInt32(array, TRACK_INFO_TRACK_LBA_OFFSET);
		uint num4 = BitConverter.ToUInt32(array, TRACK_INFO_TRACK_TOTAL_LENGTH_OFFSET);
		uint trackSectorType = BitConverter.ToUInt32(array, TRACK_INFO_TRACK_SECTOR_SIZE_OFFSET);
		if (num + num2 != num4)
		{
			throw new DiscFormatException($"Truncated track {trackIndex + 1}: expected {num4} bytes, got {num + num2} bytes");
		}
		uint trackSectorSize = GetTrackSectorSize(trackSectorType);
		uint num5 = startOffset + num * trackSectorSize;
		totalLength = num4 * trackSectorSize;
		TrackModeType val = ValidateTrackMode(trackMode);
		IDiscSector val2 = null;
		try
		{
			using FileStream fileStream = File.Open(imageFileName, FileMode.Open, FileAccess.Read, FileShare.Read);
			byte[] array2 = new byte[DiscSectorCommon.RawSectorSize];
			fileStream.Seek(num5, SeekOrigin.Begin);
			fileStream.Read(array2, 0, array2.Length);
			val2 = ValidateTrackSector(trackSectorSize, val, array2);
		}
		catch (Exception)
		{
			throw new DiscFormatException($"Unable to read the track {trackIndex + 1} of the file {imageFileName}");
		}
		return new DiscTrack(imageFileName, (long)(int)num5, (long)(num2 * trackSectorSize), num3, trackIndex + 1, val, val2);
	}

	private static TrackModeType ValidateTrackMode(uint trackMode)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return (TrackModeType)(trackMode switch
		{
			0u => 0, 
			2u => 4, 
			_ => throw new DiscFormatException($"Invalid track mode: {trackMode:X}"), 
		});
	}

	private static uint GetTrackSectorSize(uint trackSectorType)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		return trackSectorType switch
		{
			0u => 2048u, 
			1u => 2336u, 
			2u => 2352u, 
			_ => throw new DiscFormatException($"Invalid track sector: {trackSectorType:X}"), 
		};
	}

	private static IDiscSector ValidateTrackSector(uint trackSector, TrackModeType trackModeType, byte[] buffer)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		switch (trackSector)
		{
		case 2048u:
			return (IDiscSector)new ISO9660Sector();
		case 2336u:
			return (IDiscSector)new CDROMXAMode2Form1Sector();
		case 2352u:
			if ((int)trackModeType != 0)
			{
				CDROMDataModeType val = CDROMFrameHeaderConverter.ToCDROMFrameHeader(buffer, 0);
				if ((int)val != 1)
				{
					return (IDiscSector)new CDROMXAMode2Form1RawSector();
				}
				return (IDiscSector)new CDROMMode1RawSector();
			}
			return (IDiscSector)new RawSector();
		default:
			throw new DiscFormatException($"Invalid track sector size: {trackSector:X}");
		}
	}

	private static bool HasTrackStartMarkers(Stream imageStream)
	{
		byte[] array = new byte[TRACK_START_MARKER.Length];
		for (ushort num = 0; num < 2; num++)
		{
			imageStream.Read(array, 0, array.Length);
			for (ushort num2 = 0; num2 < array.Length; num2++)
			{
				if (array[num2] != TRACK_START_MARKER[num2])
				{
					return false;
				}
			}
		}
		return true;
	}

	private static bool CheckTrackEndMarkers(Stream imageStream)
	{
		byte[] array = new byte[TRACK_END_MARKER.Length];
		imageStream.Read(array, 0, array.Length);
		for (ushort num = 0; num < array.Length; num++)
		{
			if (array[num] != TRACK_END_MARKER[num])
			{
				return false;
			}
		}
		return true;
	}
}
