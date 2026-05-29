using ImageReader.DiscSectors;
using SEGATools.DiscFileSystem;
using SEGATools.FileFormat;

namespace GDRomExplorer.ImageFileFormat.ISO9660;

internal class ISO9660ImageFormat : AbstractImageFileFormat
{
	public override string[] FileExtentions => new string[1] { ".iso" };

	public override string[] FileExtentionDescriptions => new string[1] { "ISO9660镜像文件" };

	public override IDiscFileSystemConverter ImageFileConverter => (IDiscFileSystemConverter)new GenericImageConverter((IDiscSector)new ISO9660Sector());
}
