using SEGATools.DiscFileSystem;
using SEGATools.Security;

namespace GDRomExplorer.ImageFileFormat.GDI;

public interface IInitialProgramProvider
{
	InitialProgram GetInitialProgram(IDiscTrack track);
}
