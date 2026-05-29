using System;
using System.Linq;
using System.Runtime.InteropServices;

namespace ImageReader.DiscSectors;

public class CDROMFrameHeaderConverter
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private struct CDROMFrameHeader
	{
		[FieldOffset(0)]
		public byte Sync;

		[FieldOffset(12)]
		public byte Address;

		[FieldOffset(15)]
		public CDROMDataModeType Mode;
	}

	public static readonly ushort CDROM_FRAME_HEADER_SIZE = 16;

	private static readonly byte[] CDROM_FRAME_HEADER_SYNC = new byte[12]
	{
		0, 255, 255, 255, 255, 255, 255, 255, 255, 255,
		255, 0
	};

	public static CDROMDataModeType ToCDROMFrameHeader(byte[] buffer, int startIndex)
	{
		if (buffer.Length < startIndex + CDROM_FRAME_HEADER_SIZE)
		{
			throw new ArgumentOutOfRangeException();
		}
		GCHandle gCHandle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
		CDROMFrameHeader cDROMFrameHeader = (CDROMFrameHeader)Marshal.PtrToStructure(gCHandle.AddrOfPinnedObject(), typeof(CDROMFrameHeader));
		gCHandle.Free();
		if (CDROM_FRAME_HEADER_SYNC.Where((byte t, int i) => t != buffer[i]).Any())
		{
			throw new FormatException();
		}
		if (!Enum.IsDefined(typeof(CDROMDataModeType), cDROMFrameHeader.Mode))
		{
			throw new FormatException();
		}
		return cDROMFrameHeader.Mode;
	}
}
