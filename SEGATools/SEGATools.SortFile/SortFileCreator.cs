using System.Collections.Generic;
using System.IO;
using System.Linq;
using ImageReader.ISO9660.DirectoryRecords;
using SEGATools.DiscFileSystem;

namespace SEGATools.SortFile;

public class SortFileCreator
{
	public static readonly string DefaultFileName = "sortfile";

	public static void CreateSortFile(IDiscSession Session, string PathPrefix, int lowestFileWeight, string OutputSortFilePath)
	{
		List<DirectoryRecord> allSubDirectories = Session.RootDirectoryRecord.GetAllSubDirectories();
		allSubDirectories = allSubDirectories.FindAll((DirectoryRecord directoryRecord) => !directoryRecord.IsDirectory);
		allSubDirectories = allSubDirectories.OrderByDescending((DirectoryRecord directoryRecord) => directoryRecord.Extent).ToList();
		using StreamWriter streamWriter = new StreamWriter(OutputSortFilePath);
		for (int i = 0; i < allSubDirectories.Count; i++)
		{
			string text = Path.Combine(PathPrefix, allSubDirectories[i].FullPath.Substring(1));
			streamWriter.WriteLine(text.Replace("\\", "/") + " " + (i + lowestFileWeight));
		}
	}
}
