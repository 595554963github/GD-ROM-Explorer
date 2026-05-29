using System.IO;
using ImageReader.ISO9660.DirectoryRecords;
using SEGATools.DiscFileSystem;
using SEGATools.Security;

namespace SEGATools.VirtualFile;

public class VirtualFileFactory
{
	public static IVirtualFile<string> createVirtualFile(string FileName)
	{
		return new VirtualFileOnDisc(FileName);
	}

	public static IVirtualFile<DirectoryRecord> createVirtualFile(DirectoryRecord DirectoryRecord, IDiscFileSystem DiscFileSystem)
	{
		return new VirtualFileDirectoryRecord(DirectoryRecord, DiscFileSystem);
	}

	public static IVirtualFile<InitialProgramExtended> createVirtualFile(InitialProgramExtended InitialProgramExtended)
	{
		return new VirtualFileInitialProgramExtended(InitialProgramExtended);
	}

	public static IVirtualFile<System.IO.Stream> createVirtualFile(System.IO.Stream FileStream, string OriginalFileName)
	{
		return new VirtualFileStream(FileStream, OriginalFileName);
	}
}
