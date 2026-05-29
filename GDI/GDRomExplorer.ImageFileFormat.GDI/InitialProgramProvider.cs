using System;
using System.IO;
using ImageReader.Stream;
using SEGATools.DiscFileSystem;
using SEGATools.Security;
using SEGATools.VirtualFile;

namespace GDRomExplorer.ImageFileFormat.GDI;

public class InitialProgramProvider : IInitialProgramProvider
{
	public InitialProgram GetInitialProgram(IDiscTrack track)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			DiscSectorStream val = new DiscSectorStream(((IVirtualFile)track).FileInputStream, track.TrackSector);
			byte[] array;
			try
			{
				array = new byte[InitialProgram.IP_FILESIZE];
				((Stream)(object)val).Read(array, 0, array.Length);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			return InitialProgramConverter.ToInitialProgram(array, 0);
		}
		catch (Exception ex)
		{
			throw new DiscFormatException($"Invalid boot sector: {track} does not contain a valid boot sector (IP)", ex);
		}
	}
}
