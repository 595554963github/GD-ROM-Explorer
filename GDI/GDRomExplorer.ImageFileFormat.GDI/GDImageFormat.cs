using SEGATools.DiscFileSystem;
using SEGATools.FileFormat;

namespace GDRomExplorer.ImageFileFormat.GDI;

internal class GDImageFormat : AbstractImageFileFormat
{
	public override string[] FileExtentions => new string[1] { ".gdi" };

	public override string[] FileExtentionDescriptions => new string[1] { "GDROM镜像文件" };

	public override IDiscFileSystemConverter ImageFileConverter => (IDiscFileSystemConverter)(object)new GDImageBuilder();
}
