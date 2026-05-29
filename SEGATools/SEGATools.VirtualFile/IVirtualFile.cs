using System.IO;

namespace SEGATools.VirtualFile;

public interface IVirtualFile
{
	string OriginalFileName { get; set; }

	string VirtualName { get; }

	System.IO.Stream FileInputStream { get; }

	System.IO.Stream FileOutputStream { get; }
}
public interface IVirtualFile<T> : IVirtualFile
{
	T WrappedObject { get; }
}
