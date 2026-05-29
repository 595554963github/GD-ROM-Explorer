using SEGATools.DiscFileSystem;

namespace SEGATools.FileFormat;

public interface IImageFileFormat
{
	string[] FileExtentions { get; }

	string[] FileExtentionDescriptions { get; }

	IDiscFileSystemConverter ImageFileConverter { get; }

	string PluginAssemblyFileName { get; set; }
}
