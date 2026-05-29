namespace SEGATools.Security;

public class InitialProgramTrackInfo
{
	public enum ControlData
	{
		Audio = 0,
		Data = 4
	}

	public int Index { get; private set; }

	public uint FrameAddress { get; private set; }

	public uint LastFrameAddress => FrameAddress + Size - 1;

	public ControlData Ctrl { get; private set; }

	public uint Size { get; private set; }

	internal InitialProgramTrackInfo(int index, uint StartFAD, uint Size, ControlData Ctrl)
	{
		Index = index;
		FrameAddress = StartFAD;
		this.Size = Size;
		this.Ctrl = Ctrl;
	}

	public override string ToString()
	{
		return $"Track {Index} [CTLR = {Ctrl}, FAD = 0x{FrameAddress:X}, SIZE = 0x{Size:X}]";
	}
}
