using System.ComponentModel;
using System.IO;
using SEGATools.UserProcess;

namespace SEGATools.Binary;

public class BinaryPatcher : UserProcessBase
{
	public BinaryPatcher()
	{
	}

	public BinaryPatcher(IContainer container)
		: base(container)
	{
	}

	public void ApplyPatch(System.IO.Stream stream, BinaryPatch Patch)
	{
		UserProcessBase.logger.DebugFormat("Applying {0}", Patch);
		stream.Seek(Patch.Offset, SeekOrigin.Begin);
		stream.Write(Patch.Data, 0, Patch.Data.Length);
	}

	public void ApplyPatches(System.IO.Stream stream, BinaryPatch[] Patches)
	{
		foreach (BinaryPatch patch in Patches)
		{
			ApplyPatch(stream, patch);
		}
	}
}
