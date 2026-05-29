using System.IO;

namespace SEGATools.VirtualFile;

internal class VirtualFileOnDisc : VirtualFileBase<string>
{
	public override string WrappedObject { get; internal set; }

	public override System.IO.Stream FileInputStream => File.Open(base.OriginalFileName, FileMode.Open, FileAccess.Read, FileShare.Read);

	public override System.IO.Stream FileOutputStream => File.Open(base.OriginalFileName, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read);

	public VirtualFileOnDisc(string FileName)
		: base(FileName, Path.GetFileName(FileName))
	{
		WrappedObject = FileName;
	}
}
