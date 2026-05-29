namespace ImageReader.ISO9660.PathTable;

public class PathTableEntry
{
	private byte extentAttributeRecordLength;

	private uint extent;

	private ushort parentDirectoryIndex;

	private string directoryIdentifier;

	public byte ExtentAttributeRecordLength
	{
		get
		{
			return extentAttributeRecordLength;
		}
		internal set
		{
			extentAttributeRecordLength = value;
		}
	}

	public uint Extent
	{
		get
		{
			return extent;
		}
		internal set
		{
			extent = value;
		}
	}

	public ushort ParentDirectoryIndex
	{
		get
		{
			return parentDirectoryIndex;
		}
		internal set
		{
			parentDirectoryIndex = value;
		}
	}

	public string DirectoryIdentifier
	{
		get
		{
			return directoryIdentifier;
		}
		internal set
		{
			directoryIdentifier = value;
		}
	}
}
