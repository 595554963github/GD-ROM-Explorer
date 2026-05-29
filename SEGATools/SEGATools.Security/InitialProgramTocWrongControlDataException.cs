namespace SEGATools.Security;

internal class InitialProgramTocWrongControlDataException : InitialProgramTocException
{
	public int TrackNumber { get; private set; }

	public InitialProgramTrackInfo.ControlData ControlData { get; private set; }

	public InitialProgramTocWrongControlDataException(int trackNumber, InitialProgramTrackInfo.ControlData wrongCtrlValue)
		: base($"轨道{trackNumber}控制数据值错误:{wrongCtrlValue}")
	{
		TrackNumber = trackNumber;
		ControlData = wrongCtrlValue;
	}
}
