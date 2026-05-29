using System.Linq;
using SEGATools.DiscFileSystem;

namespace SEGATools.FileFormat;

public abstract class AbstractImageFileFormat : IImageFileFormat
{
	public abstract string[] FileExtentions { get; }

	public abstract string[] FileExtentionDescriptions { get; }

	public abstract IDiscFileSystemConverter ImageFileConverter { get; }

	public string PluginAssemblyFileName { get; set; }

	public override bool Equals(object obj)
	{
		if (obj == null || !typeof(IImageFileFormat).IsAssignableFrom(obj.GetType()))
		{
			return false;
		}
		IImageFileFormat imageFileFormat = (IImageFileFormat)obj;
		if (!FileExtentions.SequenceEqual(imageFileFormat.FileExtentions))
		{
			return false;
		}
		if (!FileExtentionDescriptions.SequenceEqual(imageFileFormat.FileExtentionDescriptions))
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		int num = 1;
		num += 17 * FileExtentions.GetHashCode();
		return num + 31 * FileExtentionDescriptions.GetHashCode();
	}
}
