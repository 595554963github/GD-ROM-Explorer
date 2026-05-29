using SEGATools.DiscFileSystem;
using SEGATools.FileFormat;

namespace GDRomExplorer.ImageFileFormat.CDI;

internal class CDIImageFormat : AbstractImageFileFormat
{
	public override string[] FileExtentions => new string[1] { ".cdi" };

	public override string[] FileExtentionDescriptions => new string[1] { "DiscJuggler镜像文件" };

	public override IDiscFileSystemConverter ImageFileConverter => (IDiscFileSystemConverter)(object)new CDIImageBuilder();
}
