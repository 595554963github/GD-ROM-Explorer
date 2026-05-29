using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using ImageReader.DiscSectors;
using ImageReader.ISO9660.DirectoryRecords;
using ImageReader.ISO9660.VolumeDescriptors;
using ImageReader.Stream;

namespace ImageReader.ImageReader;

public class DiscImageReader : IDisposable
{
	private static readonly Logger.ILog logger = Logger.CreateLog();

	private bool disposed;

	private IDiscSector discSector;

	private System.IO.Stream image;

	private uint numberOfFiles;

	private Dictionary<string, DirectoryRecord> pathTable;

	private uint preGap;

	private PrimaryVolumeDescriptor primaryVolumeDescriptor;

	private DiscImageReaderStatus status;

	private uint totalFileSize;

	public uint NumberOfFiles
	{
		get
		{
			ValidateStatus(DiscImageReaderStatus.OPENED);
			return numberOfFiles;
		}
	}

	public List<string> Paths
	{
		get
		{
			ValidateStatus(DiscImageReaderStatus.OPENED);
			return new List<string>(pathTable.Keys);
		}
	}

	public uint TotalFileSize
	{
		get
		{
			ValidateStatus(DiscImageReaderStatus.OPENED);
			return totalFileSize;
		}
	}

	public DiscImageReaderStatus Status => status;

	public PrimaryVolumeDescriptor PrimaryVolumeDescriptor
	{
		get
		{
			ValidateStatus(DiscImageReaderStatus.OPENED);
			return primaryVolumeDescriptor;
		}
	}

	public DirectoryRecord RootDirectoryRecord
	{
		get
		{
			ValidateStatus(DiscImageReaderStatus.OPENED);
			return primaryVolumeDescriptor.RootDirectoryRecord;
		}
	}

	public bool ParsePathTable { get; set; }

	public DiscImageReader()
	{
		disposed = false;
		ParsePathTable = false;
		status = DiscImageReaderStatus.CLOSED;
	}

	public void Open(System.IO.Stream imageStream, uint imagePreGap, IDiscSector discSector)
	{
		ValidateStatus(DiscImageReaderStatus.CLOSED);
		this.discSector = discSector;
		image = ValidateImage(imageStream);
		preGap = ValidatePreGap(imagePreGap);
		ReadImageContent();
	}

	public void Close()
	{
		if (image != null)
		{
			image.Dispose();
			image = null;
		}
		discSector = null;
		pathTable = null;
		primaryVolumeDescriptor = null;
		numberOfFiles = 0u;
		totalFileSize = 0u;
		status = DiscImageReaderStatus.CLOSED;
	}

	public bool PathExist(string Path)
	{
		ValidateStatus(DiscImageReaderStatus.OPENED);
		return GetDirectoryRecord(Path) != null;
	}

	public DirectoryRecord GetDirectoryRecord(string Path)
	{
		ValidateStatus(DiscImageReaderStatus.OPENED);
		if (string.IsNullOrEmpty(Path))
		{
			return null;
		}
		if (!System.IO.Path.IsPathRooted(Path))
		{
			throw new NotSupportedException("不支持相对路径");
		}
		if (DirectoryRecord.ROOT_DIRECTORY_NAME.Equals(Path))
		{
			return primaryVolumeDescriptor.RootDirectoryRecord;
		}
		if (pathTable.ContainsKey(Path))
		{
			return pathTable[Path];
		}
		string directoryName = System.IO.Path.GetDirectoryName(Path);
		if (pathTable.ContainsKey(directoryName))
		{
			string FileName = System.IO.Path.GetFileName(Path);
			return pathTable[directoryName].children.Find((DirectoryRecord directoryRecord) => directoryRecord.Name.Equals(FileName));
		}
		return null;
	}

	private System.IO.Stream ValidateImage(System.IO.Stream imageStream)
	{
		if (imageStream == null || !imageStream.CanRead || !imageStream.CanSeek)
		{
			throw new DiscImageReaderException($"无效的镜像流:{imageStream}");
		}
		if (imageStream.Length < VolumeDescriptor.VolumeDescriptorStartLba * discSector.Size + VolumeDescriptor.VolumeDescriptorSize)
		{
			throw new DiscImageReaderException($"镜像流太小:{imageStream}");
		}
		return imageStream;
	}

	private uint ValidatePreGap(uint preGap)
	{
		if (preGap < 0)
		{
			throw new ArgumentOutOfRangeException("preGap", "must be positive");
		}
		return preGap;
	}

	private void ValidateStatus(DiscImageReaderStatus expectedStatus)
	{
		if (status != expectedStatus)
		{
			throw new ObjectDisposedException(GetType().FullName);
		}
	}

	private void ReadImageContent()
	{
		try
		{
			primaryVolumeDescriptor = ReadPrimaryVolumeDescriptor();
			numberOfFiles = 0u;
			totalFileSize = 0u;
			Dictionary<string, List<DirectoryRecord>> directories = ReadDirectories(primaryVolumeDescriptor, pathTable);
			logger.DebugFormat("{0} {1}在文件表中找到", numberOfFiles, (numberOfFiles > 1) ? "files" : "file");
			if (ParsePathTable)
			{
				pathTable = ReadPathTable(primaryVolumeDescriptor);
			}
			else
			{
				pathTable = ComputePathTable(directories);
			}
			logger.DebugFormat("{0} {1}在路径列表中找到", pathTable.Count, (pathTable.Count > 1) ? "paths" : "path");
			status = DiscImageReaderStatus.OPENED;
			logger.Debug("镜像内容已成功读取");
		}
		catch (Exception ex)
		{
			logger.DebugFormat("无法读取镜像内容:{0}", ex);
			Close();
			throw new DiscImageReaderException("镜像内容是无效的", ex);
		}
	}

	private PrimaryVolumeDescriptor ReadPrimaryVolumeDescriptor()
	{
		byte[] array = new byte[VolumeDescriptor.VolumeDescriptorSize];
		using (DiscSectorStream discSectorStream = new DiscSectorStream(image, discSector, VolumeDescriptor.VolumeDescriptorStartLba, VolumeDescriptor.VolumeDescriptorSize, autoReleaseSource: false))
		{
			discSectorStream.Read(array, 0, array.Length);
			GCHandle gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			VolumeDescriptor volumeDescriptor = (VolumeDescriptor)Marshal.PtrToStructure(gCHandle.AddrOfPinnedObject(), typeof(VolumeDescriptor));
			gCHandle.Free();
			string @string;
			try
			{
				@string = Encoding.ASCII.GetString(volumeDescriptor.StandardIdentifier);
			}
			catch (DecoderFallbackException)
			{
				throw new DiscImageReaderException("错误的标准识别器");
			}
			if (!"CD001".Equals(@string) || VolumeDescriptor.VolumeDescriptorVersion != volumeDescriptor.Version || volumeDescriptor.Type != VolumeDescriptorType.PRIMARY_VOLUME_DESCRIPTOR)
			{
				throw new DiscImageReaderException("找不到主卷描述符");
			}
		}
		PrimaryVolumeDescriptor primaryVolumeDescriptor = VolumeDescriptorConverter.ToPrimaryVolumeDescriptor(array, 0);
		if (primaryVolumeDescriptor.RootDirectoryRecord.Extent < preGap)
		{
			throw new DiscImageReaderException("根目录记录范围必须为正");
		}
		return primaryVolumeDescriptor;
	}

	private Dictionary<string, DirectoryRecord> ReadPathTable(PrimaryVolumeDescriptor PrimVolDesc)
	{
		int num = 0;
		int num2 = 0;
		string empty = string.Empty;
		Dictionary<string, DirectoryRecord> dictionary = new Dictionary<string, DirectoryRecord>();
		List<string> list = new List<string>();
		_ = PrimVolDesc.PathTableLocation;
		_ = PrimVolDesc.LogicalBlockSize;
		byte[] array = new byte[PrimVolDesc.PathTableSize];
		DiscSectorStream discSectorStream = new DiscSectorStream(image, discSector, PrimVolDesc.PathTableLocation - preGap, PrimVolDesc.PathTableSize, autoReleaseSource: false);
		discSectorStream.Read(array, 0, array.Length);
		while (num < PrimVolDesc.PathTableSize)
		{
			num2 = array[num];
			ushort num3 = 0;
			if (num2 > 0)
			{
				uint num4 = BitConverter.ToUInt32(array, num + 2);
				num3 = BitConverter.ToUInt16(array, num + 6);
				empty = Encoding.Default.GetString(array, num + 8, num2);
				if (!string.IsNullOrEmpty(empty))
				{
					if (DirectoryRecord.ROOT_OR_SELF_DIRECTORY_FILE_IDENTIFIER == (byte)empty[0])
					{
						empty = DirectoryRecord.ROOT_DIRECTORY_NAME;
					}
					string path = ((num3 <= 1) ? DirectoryRecord.ROOT_DIRECTORY_NAME : list[num3 - 1]);
					string text = Path.Combine(path, empty);
					dictionary.Add(text, null);
					list.Add(text);
					logger.DebugFormat("Path {0} located at LBA {1}", text, num4);
				}
			}
			num += num2 + 8;
			if (num2 % 2 > 0)
			{
				num++;
			}
			if (num2 == 0)
			{
				num++;
			}
			if (num3 == 0)
			{
				num++;
			}
		}
		if (dictionary.Count == 0)
		{
			dictionary.Add(DirectoryRecord.ROOT_DIRECTORY_NAME, null);
		}
		return dictionary;
	}

	private Dictionary<string, List<DirectoryRecord>> ReadDirectories(PrimaryVolumeDescriptor pvd, Dictionary<string, DirectoryRecord> pathTable)
	{
		Dictionary<string, List<DirectoryRecord>> dictionary = new Dictionary<string, List<DirectoryRecord>>();
		ReadDirectoriesRec(primaryVolumeDescriptor, primaryVolumeDescriptor.RootDirectoryRecord.Name, pvd.RootDirectoryRecord, dictionary);
		return dictionary;
	}

	private void ReadDirectoriesRec(PrimaryVolumeDescriptor Pvd, string parentPath, DirectoryRecord directoryRecord, Dictionary<string, List<DirectoryRecord>> directories)
	{
		byte[] array = new byte[directoryRecord.ExtentSize];
		List<DirectoryRecord> list = new List<DirectoryRecord>();
		DiscSectorStream discSectorStream = new DiscSectorStream(image, discSector, directoryRecord.Extent - preGap, directoryRecord.ExtentSize, autoReleaseSource: false);
		discSectorStream.Read(array, 0, (int)directoryRecord.ExtentSize);
		int num = 0;
		while (num < directoryRecord.ExtentSize)
		{
			ushort num2 = array[num];
			if (num2 > 0)
			{
				DirectoryRecord directoryRecord2 = DirectoryRecordConverter.ToDirectoryRecord(array, num);
				if (!DirectoryRecord.SELF_DIRECTORY_NAME.Equals(directoryRecord2.Name) && !DirectoryRecord.PARENT_DIRECTORY_NAME.Equals(directoryRecord2.Name))
				{
					if (directoryRecord2.IsDirectory)
					{
						string key = Path.Combine(parentPath, directoryRecord2.Name);
						list.Add(directoryRecord2);
						if (!directories.ContainsKey(key))
						{
							directories.Add(key, new List<DirectoryRecord>());
						}
					}
					else
					{
						totalFileSize += directoryRecord2.ExtentSize;
						numberOfFiles++;
					}
					if (!directories.ContainsKey(parentPath))
					{
						directories.Add(parentPath, new List<DirectoryRecord>());
					}
					directories[parentPath].Add(directoryRecord2);
					directoryRecord2.parent = directoryRecord;
					directoryRecord.children.Add(directoryRecord2);
				}
				num += num2;
			}
			else
			{
				num++;
			}
		}
		foreach (DirectoryRecord item in list)
		{
			string parentPath2 = Path.Combine(parentPath, item.Name);
			ReadDirectoriesRec(Pvd, parentPath2, item, directories);
		}
	}

	private Dictionary<string, DirectoryRecord> ComputePathTable(Dictionary<string, List<DirectoryRecord>> directories)
	{
		Dictionary<string, DirectoryRecord> dictionary = new Dictionary<string, DirectoryRecord>();
		foreach (KeyValuePair<string, List<DirectoryRecord>> directory in directories)
		{
			foreach (DirectoryRecord item in directory.Value.FindAll((DirectoryRecord dr) => dr.IsDirectory))
			{
				if (!dictionary.Keys.Contains(item.ParentDirectory.FullPath))
				{
					dictionary.Add(item.ParentDirectory.FullPath, item.ParentDirectory);
				}
				if (!dictionary.Keys.Contains(item.FullPath))
				{
					dictionary.Add(item.FullPath, item);
				}
			}
		}
		return dictionary;
	}

	public virtual void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing)
			{
				Close();
			}
			disposed = true;
		}
	}
}
