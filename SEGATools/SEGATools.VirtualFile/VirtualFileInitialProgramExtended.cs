using System.IO;
using SEGATools.Security;

namespace SEGATools.VirtualFile;

internal class VirtualFileInitialProgramExtended : VirtualFileBase<InitialProgramExtended>
{
	public override InitialProgramExtended WrappedObject { get; internal set; }

	public override System.IO.Stream FileInputStream => WrappedObject.Stream;

	public override System.IO.Stream FileOutputStream => null;

	public VirtualFileInitialProgramExtended(InitialProgramExtended InitialProgram)
		: base(string.Empty, InitialProgram.FileName)
	{
		WrappedObject = InitialProgram;
	}
}
