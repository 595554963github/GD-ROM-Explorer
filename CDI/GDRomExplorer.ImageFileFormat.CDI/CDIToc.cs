using System.Collections.Generic;
using SEGATools.DiscFileSystem;

namespace GDRomExplorer.ImageFileFormat.CDI;

internal class CDIToc
{
	internal CDIHeader cdiHeader;

	internal ushort numberOfSessions;

	internal ushort[] numberOfTracks;

	internal List<IDiscSession> sessions;

	internal CDIToc(CDIHeader cdiHeader)
	{
		this.cdiHeader = cdiHeader;
		sessions = new List<IDiscSession>();
	}
}
