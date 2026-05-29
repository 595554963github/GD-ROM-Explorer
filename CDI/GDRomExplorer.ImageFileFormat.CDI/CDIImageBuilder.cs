using System.IO;
using SEGATools.DiscFileSystem;

namespace GDRomExplorer.ImageFileFormat.CDI;

public class CDIImageBuilder : IDiscFileSystemConverter
{
	public IDiscFileSystem ToDiscFileSystem(string imageFileName)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		CDIHeader cDIHeader;
		using (FileStream imageStream = File.Open(imageFileName, FileMode.Open, FileAccess.Read, FileShare.Read))
		{
			cDIHeader = CDIHeaderConverter.ToCDIHeader(imageStream);
		}
		if (cDIHeader.cdiVersion == CDIVersion.CDI_VERSION_UNKNOWN)
		{
			throw new DiscFormatException($"不支持的CDI版本0x{cDIHeader.rawCdiVersion:X}");
		}
		CDIToc cDIToc = null;
		using (FileStream imageStream2 = File.Open(imageFileName, FileMode.Open, FileAccess.Read, FileShare.Read))
		{
			cDIToc = CDITocConverter.ToCdiToc(cDIHeader, imageStream2, imageFileName);
		}
		return (IDiscFileSystem)new DiscFileSystem(imageFileName, cDIToc.sessions, true, false);
	}
}
