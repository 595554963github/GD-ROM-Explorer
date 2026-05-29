using System;
using System.IO;
using SEGATools.DiscFileSystem;

namespace GDRomExplorer.ImageFileFormat.CDI;

internal class CDIHeaderConverter
{
	private static readonly byte HEADER_MIN_SIZE = 8;

	private static readonly short HEADER_OFFSET = -8;

	private static readonly short HEADER_SIZE = 8;

	internal static CDIHeader ToCDIHeader(Stream imageStream)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (imageStream.Length < HEADER_MIN_SIZE)
		{
			throw new DiscFormatException("The stream is too small");
		}
		CDIHeader cDIHeader = new CDIHeader();
		byte[] array = new byte[HEADER_SIZE];
		imageStream.Seek(HEADER_OFFSET, SeekOrigin.End);
		imageStream.Read(array, 0, HEADER_SIZE);
		cDIHeader.rawCdiVersion = BitConverter.ToUInt32(array, 0);
		if (cDIHeader.rawCdiVersion == 2147483652u || cDIHeader.rawCdiVersion == 2147483653u || cDIHeader.rawCdiVersion == 2147483654u)
		{
			cDIHeader.cdiVersion = (CDIVersion)cDIHeader.rawCdiVersion;
		}
		else
		{
			cDIHeader.cdiVersion = CDIVersion.CDI_VERSION_UNKNOWN;
		}
		cDIHeader.headerOffset = BitConverter.ToUInt32(array, 4);
		if ((uint)cDIHeader.cdiVersion > 2147483653u)
		{
			cDIHeader.headerOffset = (uint)(int)imageStream.Length - cDIHeader.headerOffset;
		}
		return cDIHeader;
	}
}
