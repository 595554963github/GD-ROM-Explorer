using System;
using System.IO;

namespace SEGATools.VirtualFile;

internal abstract class VirtualFileBase<T> : IVirtualFile<T>, IVirtualFile, IEquatable<IVirtualFile>
{
	public string OriginalFileName { get; set; }

	public string VirtualName { get; private set; }

	public abstract T WrappedObject { get; internal set; }

	public abstract System.IO.Stream FileInputStream { get; }

	public abstract System.IO.Stream FileOutputStream { get; }

	protected VirtualFileBase(string OriginalFileName, string VirtualName)
	{
		this.OriginalFileName = OriginalFileName;
		this.VirtualName = VirtualName;
	}

	public override int GetHashCode()
	{
		int num = 1;
		num += 17 * OriginalFileName.GetHashCode();
		return num + 31 * VirtualName.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		IVirtualFile virtualFile = obj as IVirtualFile;
		if (!object.ReferenceEquals(virtualFile, null))
		{
			return Equals(virtualFile);
		}
		return false;
	}

	public bool Equals(IVirtualFile virtualFileBase)
	{
		if (string.Equals(VirtualName, virtualFileBase.VirtualName, StringComparison.Ordinal))
		{
			return string.Equals(OriginalFileName, virtualFileBase.OriginalFileName, StringComparison.Ordinal);
		}
		return false;
	}
}
