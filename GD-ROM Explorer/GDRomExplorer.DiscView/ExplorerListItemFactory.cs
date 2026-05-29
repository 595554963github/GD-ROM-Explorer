using System.Drawing;
using System.Windows.Forms;
using GDRomExplorer.Resources;
using ImageReader.ISO9660.DirectoryRecords;
using SEGATools.DiscFileSystem;
using SEGATools.Formater;

namespace GDRomExplorer.DiscView;

public class ExplorerListItemFactory
{
	public static ListViewItem CreateItem(DirectoryRecord DirectoryRecord, IDiscFileSystem Disc)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Expected O, but got Unknown
		ListViewItem val = new ListViewItem(DirectoryRecord.Name, DirectoryRecord.IsDirectory ? 1 : 0);
		val.Name = DirectoryRecord.Name;
		val.Tag = DirectoryRecord;
		val.UseItemStyleForSubItems = true;
		val.ToolTipText = ExplorerToolTipFactory.CreateToolTipText(DirectoryRecord);
		val.SubItems.Add(SizeFormater.ToHumanReadableSize(DirectoryRecord.ExtentSize));
		val.SubItems.Add(DirectoryRecord.ExtentSize.ToString());
		val.SubItems.Add(DirectoryRecord.Extent.ToString());
		if (DirectoryRecord.RecordingDateTime.HasValue)
		{
			val.SubItems.Add($"{DirectoryRecord.RecordingDateTime:G}");
		}
		else
		{
			val.SubItems.Add(Strings.InvalidDateTimeText);
		}
		if (!DirectoryRecord.HasValidFileIdentifier)
		{
			val.BackColor = Color.OrangeRed;
			val.ForeColor = Color.White;
			val.ToolTipText = Strings.ToolTipInvalidFileIdentifier;
		}
		else if (Disc.MainBinary != null && Disc.MainBinary.FullPath.Equals(DirectoryRecord.FullPath))
		{
			val.Font = new Font(val.Font, (FontStyle)1);
			val.ToolTipText = string.Format(Strings.ToolTipMainBinaryWithFormat, DirectoryRecord.Name);
		}
		return val;
	}

	public static ListViewItem CreateParentDirectoryItem(DirectoryRecord DirectoryRecord)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		ListViewItem val = new ListViewItem(DirectoryRecord.PARENT_DIRECTORY_NAME, 2);
		val.Name = DirectoryRecord.PARENT_DIRECTORY_NAME;
		val.Tag = DirectoryRecord;
		return val;
	}
}
