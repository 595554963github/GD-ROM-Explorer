namespace SEGATools.Security;

public class InitialProgramInvalidHardwareIdException : InitialProgramException
{
	public InitialProgramInvalidHardwareIdException()
		: base("invalid hardware ID")
	{
	}
}
