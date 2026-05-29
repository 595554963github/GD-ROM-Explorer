using System.IO;
using ImageReader.ISO9660.DirectoryRecords;
using SEGATools.DiscFileSystem;

namespace SEGATools.VirtualFile;

internal class VirtualFileDirectoryRecord : VirtualFileBase<DirectoryRecord>
{
	public override DirectoryRecord WrappedObject { get; internal set; }

	private IDiscFileSystem DiscFileSystem { get; set; }

	public override System.IO.Stream FileInputStream => DiscFileSystem.GetDiscStreamForDirectoryRecord(WrappedObject);

	public override System.IO.Stream FileOutputStream => null;

	public VirtualFileDirectoryRecord(DirectoryRecord DirectoryRecord, IDiscFileSystem DiscFileSystem)
		: base(DiscFileSystem.FileName, DirectoryRecord.Name)
	{
		WrappedObject = DirectoryRecord;
		this.DiscFileSystem = DiscFileSystem;
	}
}
