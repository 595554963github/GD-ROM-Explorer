using System.IO;

namespace SEGATools.VirtualFile;

internal class VirtualFileStream : VirtualFileBase<System.IO.Stream>
{
	public override System.IO.Stream WrappedObject { get; internal set; }

	public override System.IO.Stream FileInputStream => WrappedObject;

	public override System.IO.Stream FileOutputStream => null;

	public VirtualFileStream(System.IO.Stream FileStream, string FileName)
		: base(FileName, Path.GetFileName(FileName))
	{
		WrappedObject = FileStream;
	}
}
