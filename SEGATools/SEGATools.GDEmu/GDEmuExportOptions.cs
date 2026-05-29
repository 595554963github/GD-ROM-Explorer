using System.IO;

namespace SEGATools.GDEmu;

public class GDEmuExportOptions
{
	private static readonly string GDEMU_DEFAULT_DISC_IMAGE_FILE_NAME = "disc.gdi";

	public bool RegionFree;

	public bool ForceVGA;

	public string OutputPath;

	public string GDIFileName => GDEMU_DEFAULT_DISC_IMAGE_FILE_NAME;

	public string GetOutputGDIFilePath()
	{
		return Path.Combine(OutputPath, GDIFileName);
	}
}
