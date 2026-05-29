using ImageReader.DiscSectors;
using SEGATools.DiscFileSystem;
using SEGATools.FileFormat;

namespace GDRomExplorer.ImageFileFormat.BIN;

internal class BinaryImageFormat : AbstractImageFileFormat
{
	public override string[] FileExtentions => new string[1] { ".bin" };

	public override string[] FileExtentionDescriptions => new string[1] { "二进制镜像文件" };

	public override IDiscFileSystemConverter ImageFileConverter => (IDiscFileSystemConverter)new GenericImageConverter((IDiscSector)new CDROMMode1RawSector());
}
