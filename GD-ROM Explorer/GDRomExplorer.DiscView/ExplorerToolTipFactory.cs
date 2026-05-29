using System.Text;
using GDRomExplorer.Resources;
using ImageReader.ISO9660.DirectoryRecords;
using SEGATools.Formater;

namespace GDRomExplorer.DiscView;

public class ExplorerToolTipFactory
{
	public static string CreateToolTipText(DirectoryRecord directoryRecord)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (directoryRecord.IsDirectory)
		{
			stringBuilder.AppendLine(string.Format(Strings.ToolTipFileSizeWithFormat, SizeFormater.ToHumanReadableSize(directoryRecord.UsedSpace)));
			int count = directoryRecord.GetAllSubFiles().Count;
			int count2 = directoryRecord.GetAllSubFolder().Count;
			stringBuilder.AppendLine(string.Format(Strings.ToolTipDirectoryContentWithFormat, count, (count > 1) ? Strings.ToolTipFiles : Strings.ToolTipFile, count2, (count2 > 1) ? Strings.ToolTipDirectories : Strings.ToolTipDirectory));
		}
		return stringBuilder.ToString();
	}
}
