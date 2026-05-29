using System;
using System.Collections;
using System.Windows.Forms;
using ImageReader.ISO9660.DirectoryRecords;

namespace GDRomExplorer.Others;

public class ListViewColumnSorter : IComparer
{
	public int SortColumn;

	public SortOrder Order;

	private CaseInsensitiveComparer ObjectCompare;

	public ListViewColumnSorter()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		SortColumn = 0;
		Order = (SortOrder)0;
		ObjectCompare = new CaseInsensitiveComparer();
	}

	public int Compare(object x, object y)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Invalid comparison between Unknown and I4
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Invalid comparison between Unknown and I4
		ListViewItem val = (ListViewItem)x;
		ListViewItem val2 = (ListViewItem)y;
		int num;
		if (val.Name.Equals(DirectoryRecord.PARENT_DIRECTORY_NAME))
		{
			num = (((int)Order != 1) ? 1 : (-1));
		}
		else if (val.Tag != null && val2.Tag != null)
		{
			DirectoryRecord directoryRecord = (DirectoryRecord)val.Tag;
			DirectoryRecord directoryRecord2 = (DirectoryRecord)val2.Tag;
			switch (SortColumn)
			{
			case 0:
				num = CompareFilename(directoryRecord, directoryRecord2);
				break;
			case 1:
			case 2:
				num = ObjectCompare.Compare(directoryRecord.ExtentSize, directoryRecord2.ExtentSize);
				break;
			case 3:
				num = ObjectCompare.Compare(directoryRecord.Extent, directoryRecord2.Extent);
				break;
			case 4:
				num = CompareDateTime(directoryRecord.RecordingDateTime, directoryRecord2.RecordingDateTime);
				break;
			default:
				num = ObjectCompare.Compare(val.SubItems[SortColumn].Text, val2.SubItems[SortColumn].Text);
				break;
			}
		}
		else
		{
			num = ObjectCompare.Compare(val.SubItems[SortColumn].Text, val2.SubItems[SortColumn].Text);
		}
		if ((int)Order == 1)
		{
			return num;
		}
		if ((int)Order == 2)
		{
			return -num;
		}
		return 0;
	}

	private int CompareFilename(DirectoryRecord x, DirectoryRecord y)
	{
		int num = 0;
		if (x.IsDirectory && !y.IsDirectory)
		{
			return -1;
		}
		if (y.IsDirectory && !x.IsDirectory)
		{
			return 1;
		}
		return ObjectCompare.Compare(x.Name, y.Name);
	}

	private int CompareDateTime(DateTime? x, DateTime? y)
	{
		if (!x.HasValue && !y.HasValue)
		{
			return 0;
		}
		if (!x.HasValue)
		{
			return 1;
		}
		if (!y.HasValue)
		{
			return -1;
		}
		return DateTime.Compare(x.Value, y.Value);
	}
}
