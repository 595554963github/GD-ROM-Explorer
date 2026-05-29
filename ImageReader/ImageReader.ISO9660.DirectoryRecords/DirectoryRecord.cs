using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ImageReader.ISO9660.DirectoryRecords;

public class DirectoryRecord
{
	public static readonly char DIRECTORY_SEPARATOR_CHAR = Path.DirectorySeparatorChar;

	public static readonly string DIRECTORY_SEPARATOR = DIRECTORY_SEPARATOR_CHAR.ToString();

	public static readonly string ROOT_DIRECTORY_NAME = DIRECTORY_SEPARATOR_CHAR.ToString();

	public static readonly string SELF_DIRECTORY_NAME = ".";

	public static readonly string PARENT_DIRECTORY_NAME = "..";

	internal static readonly byte ROOT_OR_SELF_DIRECTORY_FILE_IDENTIFIER = 0;

	internal static readonly byte PARENT_DIRECTORY_FILE_IDENTIFIER = 1;

	internal ushort extendAttributeLength;

	internal uint extentTypeL;

	internal uint extentTypeM;

	internal uint extentSizeTypeL;

	internal uint extentSizeTypeM;

	internal ushort fileUnitSize;

	internal ushort fileGapSize;

	internal ushort volumeSequenceNumberTypeL;

	internal ushort volumeSequenceNumberTypeM;

	internal DirectoryRecord parent;

	internal List<DirectoryRecord> children;

	public byte RecordLength { get; internal set; }

	public string Name { get; internal set; }

	public uint Extent
	{
		get
		{
			if (!BitConverter.IsLittleEndian)
			{
				return extentTypeM;
			}
			return extentTypeL;
		}
	}

	public uint ExtentSize
	{
		get
		{
			if (!BitConverter.IsLittleEndian)
			{
				return extentSizeTypeM;
			}
			return extentSizeTypeL;
		}
	}

	public DateTime? RecordingDateTime { get; internal set; }

	public DirectoryRecordFlags Flags { get; internal set; }

	public bool HasValidFileIdentifier { get; internal set; }

	public ushort VolumeSequenceNumber
	{
		get
		{
			if (!BitConverter.IsLittleEndian)
			{
				return volumeSequenceNumberTypeM;
			}
			return volumeSequenceNumberTypeL;
		}
	}

	public int Depth
	{
		get
		{
			if (IsRoot)
			{
				return 0;
			}
			return FullPath.Split(new char[1] { Path.DirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries).Length;
		}
	}

	public bool IsHidden => (Flags & DirectoryRecordFlags.HIDDEN_FILE) != 0;

	public bool IsDirectory => (Flags & DirectoryRecordFlags.DIRECTORY) != 0;

	public bool IsAssociated => (Flags & DirectoryRecordFlags.ASSOCIATED_FILE) != 0;

	public bool HasExtentedAttributeRecord => (Flags & DirectoryRecordFlags.EXTENDED_ATTRIBUTE_RECORD) != 0;

	public bool HasOwnerAndGroupPermissions => (Flags & DirectoryRecordFlags.OWNER_AND_GROUP_PERMISSIONS) != 0;

	public bool HasReservedFlags => (Flags & DirectoryRecordFlags.RESERVED_FLAGS) != 0;

	public bool IsNotFinalRecord => (Flags & DirectoryRecordFlags.NOT_FINAL_RECORD) != 0;

	public bool IsRoot => parent == null;

	public DirectoryRecord RootDirectory
	{
		get
		{
			if (IsRoot)
			{
				return this;
			}
			return parent.RootDirectory;
		}
	}

	public DirectoryRecord ParentDirectory => parent;

	public List<DirectoryRecord> SubDirectories => children;

	public string FullPath
	{
		get
		{
			if (parent != null)
			{
				return Path.Combine(parent.FullPath, Name);
			}
			return Name;
		}
	}

	public uint UsedSpace
	{
		get
		{
			if (IsDirectory)
			{
				uint num = 0u;
				{
					foreach (DirectoryRecord child in children)
					{
						num += child.UsedSpace;
					}
					return num;
				}
			}
			return ExtentSize;
		}
	}

	public static string FindCommonPathPrefix(List<DirectoryRecord> directoryRecords)
	{
		if (directoryRecords.Count < 1)
		{
			return null;
		}
		Dictionary<DirectoryRecord, string> dictionary = new Dictionary<DirectoryRecord, string>();
		foreach (DirectoryRecord directoryRecord in directoryRecords)
		{
			if (!directoryRecord.IsDirectory)
			{
				dictionary[directoryRecord] = Path.GetDirectoryName(directoryRecord.FullPath);
			}
			else
			{
				dictionary[directoryRecord] = directoryRecord.FullPath;
			}
		}
		int minDepth = dictionary.Min((KeyValuePair<DirectoryRecord, string> pkv) => pkv.Value.Split(new char[1] { DIRECTORY_SEPARATOR_CHAR }, StringSplitOptions.RemoveEmptyEntries).Length);
		string pathPrefix = dictionary.First((KeyValuePair<DirectoryRecord, string> pkv) => pkv.Value.Split(new char[1] { DIRECTORY_SEPARATOR_CHAR }, StringSplitOptions.RemoveEmptyEntries).Length == minDepth).Value;
		for (int i = 0; i < minDepth; i++)
		{
			if (directoryRecords.TrueForAll((DirectoryRecord dr) => dr.FullPath.StartsWith(pathPrefix)))
			{
				break;
			}
			pathPrefix = Path.GetDirectoryName(pathPrefix);
		}
		if (directoryRecords.Count == 1 && directoryRecords[0].IsDirectory && !directoryRecords[0].IsRoot)
		{
			pathPrefix = Path.GetDirectoryName(pathPrefix);
		}
		return pathPrefix;
	}

	internal DirectoryRecord()
	{
		children = new List<DirectoryRecord>();
	}

	public bool IsFlagSet(DirectoryRecordFlags flags)
	{
		return (Flags & flags) != 0;
	}

	public List<DirectoryRecord> GetAllSubFolder()
	{
		List<DirectoryRecord> list = new List<DirectoryRecord>();
		GetAllSubDirectoriesRec(list, includeFolders: true, includeFiles: false);
		return list;
	}

	public List<DirectoryRecord> GetAllSubFiles()
	{
		List<DirectoryRecord> list = new List<DirectoryRecord>();
		GetAllSubDirectoriesRec(list, includeFolders: false, includeFiles: true);
		return list;
	}

	public List<DirectoryRecord> GetAllSubDirectories()
	{
		List<DirectoryRecord> list = new List<DirectoryRecord>();
		GetAllSubDirectoriesRec(list, includeFolders: true, includeFiles: true);
		return list;
	}

	private void GetAllSubDirectoriesRec(List<DirectoryRecord> list, bool includeFolders, bool includeFiles)
	{
		foreach (DirectoryRecord child in children)
		{
			if (includeFolders && child.IsDirectory)
			{
				list.Add(child);
			}
			if (includeFiles && !child.IsDirectory)
			{
				list.Add(child);
			}
			child.GetAllSubDirectoriesRec(list, includeFolders, includeFiles);
		}
	}

	public bool Contains(string directoryRecordName)
	{
		return children.Find((DirectoryRecord directoryRecord) => directoryRecord.Name.Equals(directoryRecordName)) != null;
	}

	public DirectoryRecord Find(DirectoryRecord directoryRecord)
	{
		if (directoryRecord == this)
		{
			return this;
		}
		DirectoryRecord directoryRecord2 = null;
		if (directoryRecord.FullPath.StartsWith(FullPath))
		{
			foreach (DirectoryRecord child in children)
			{
				directoryRecord2 = child.Find(directoryRecord);
				if (directoryRecord2 != null)
				{
					break;
				}
			}
		}
		return directoryRecord2;
	}

	public DirectoryRecord Find(string path)
	{
		if (FullPath.Equals(path))
		{
			return this;
		}
		DirectoryRecord directoryRecord = null;
		if (path.StartsWith(FullPath))
		{
			foreach (DirectoryRecord child in children)
			{
				directoryRecord = child.Find(path);
				if (directoryRecord != null)
				{
					break;
				}
			}
		}
		return directoryRecord;
	}
}
