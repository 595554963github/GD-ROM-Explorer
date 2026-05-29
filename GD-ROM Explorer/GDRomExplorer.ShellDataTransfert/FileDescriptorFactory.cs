using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ImageReader.ISO9660.DirectoryRecords;
using ImageReader.Stream;
using SEGATools.DiscFileSystem;
using SEGATools.Security;
using SEGATools.VirtualFile;

namespace GDRomExplorer.ShellDataTransfert;

public class FileDescriptorFactory
{
	private static readonly string DEFAULT_FILENAME = "no_name";

	public static FileDescriptor createFromVirtualFile(IVirtualFile virtualFile)
	{
		FileDescriptor fileDescriptor = new FileDescriptor();
		Stream fileInputStream = virtualFile.FileInputStream;
		fileDescriptor.FileName = virtualFile.VirtualName;
		fileDescriptor.WriteTime = DateTime.Now;
		fileDescriptor.IsDirectory = false;
		fileDescriptor.Data = fileInputStream;
		fileDescriptor.FileSize = fileInputStream.Length;
		return fileDescriptor;
	}

	private static FileDescriptor createFromDirectoryRecord(DirectoryRecord directoryRecord, IDiscFileSystem discFileSystem, string directoryRecordFileName)
	{
		string fileName = directoryRecordFileName;
		if (string.Empty.Equals(directoryRecordFileName))
		{
			fileName = DEFAULT_FILENAME;
		}
		FileDescriptor fileDescriptor = new FileDescriptor();
		DiscSectorStream discStreamForDirectoryRecord = discFileSystem.GetDiscStreamForDirectoryRecord(directoryRecord);
		fileDescriptor.FileName = fileName;
		fileDescriptor.WriteTime = (directoryRecord.RecordingDateTime.HasValue ? directoryRecord.RecordingDateTime.Value : DateTime.Now);
		fileDescriptor.IsDirectory = directoryRecord.IsDirectory;
		fileDescriptor.Data = discStreamForDirectoryRecord;
		fileDescriptor.FileSize = (directoryRecord.IsDirectory ? 0 : discStreamForDirectoryRecord.Length);
		return fileDescriptor;
	}

	public static FileDescriptor[] createFromDirectoryRecordTree(DirectoryRecord directoryRecord, IDiscFileSystem discFileSystem)
	{
		List<FileDescriptor> list = new List<FileDescriptor>();
		int num = 1;
		if (!directoryRecord.IsRoot)
		{
			num = directoryRecord.ParentDirectory.FullPath.Length;
			if (!directoryRecord.ParentDirectory.IsRoot)
			{
				num++;
			}
			list.Add(createFromDirectoryRecord(directoryRecord, discFileSystem, directoryRecord.Name));
		}
		foreach (DirectoryRecord allSubDirectory in directoryRecord.GetAllSubDirectories())
		{
			string directoryRecordFileName = allSubDirectory.FullPath.Remove(0, num);
			list.Add(createFromDirectoryRecord(allSubDirectory, discFileSystem, directoryRecordFileName));
		}
		return list.ToArray();
	}

	public static DataObject createDataObject(object Handle, IDiscFileSystem Disc)
	{
		DataObjectEx dataObjectEx = new DataObjectEx();
		FileDescriptor[] items;
		if (Handle is DirectoryRecord)
		{
			items = createFromDirectoryRecordTree(Handle as DirectoryRecord, Disc);
		}
		else if (Handle is InitialProgramExtended)
		{
			IVirtualFile virtualFile = VirtualFileFactory.createVirtualFile(Handle as InitialProgramExtended);
			items = new FileDescriptor[1] { createFromVirtualFile(virtualFile) };
		}
		else if (Handle is IVirtualFile)
		{
			items = new FileDescriptor[1] { createFromVirtualFile(Handle as IVirtualFile) };
		}
		else
		{
			if (!(Handle is IList<DirectoryRecord>))
			{
				return null;
			}
			IList<DirectoryRecord> list = Handle as IList<DirectoryRecord>;
			List<FileDescriptor> list2 = new List<FileDescriptor>(list.Count);
			foreach (DirectoryRecord item in list)
			{
				FileDescriptor[] source = createFromDirectoryRecordTree(item, Disc);
				list2.AddRange(source.ToList());
			}
			items = list2.ToArray();
		}
		dataObjectEx.SetItems(items);
		return (DataObject)(object)dataObjectEx;
	}
}
