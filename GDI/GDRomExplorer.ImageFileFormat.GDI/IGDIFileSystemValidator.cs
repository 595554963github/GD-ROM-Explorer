using SEGATools.DiscFileSystem;

namespace GDRomExplorer.ImageFileFormat.GDI;

public interface IGDIFileSystemValidator
{
	void CheckDiscTrackSize(IDiscTrack track);

	void CheckDiscFileSystem(IDiscFileSystem disc);
}
