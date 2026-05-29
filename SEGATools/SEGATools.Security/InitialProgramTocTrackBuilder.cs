namespace SEGATools.Security;

public class InitialProgramTocTrackBuilder
{
	private int Index;

	private uint StartFAD;

	private uint Size;

	private InitialProgramTrackInfo.ControlData Ctrl;

	private InitialProgramTocTrackBuilder()
	{
	}

	public InitialProgramTocTrackBuilder WithIndex(int Index)
	{
		this.Index = Index;
		return this;
	}

	public InitialProgramTocTrackBuilder WithStartFAD(uint StartFAD)
	{
		this.StartFAD = StartFAD;
		return this;
	}

	public InitialProgramTocTrackBuilder WithCtrl(InitialProgramTrackInfo.ControlData Ctrl)
	{
		this.Ctrl = Ctrl;
		return this;
	}

	public InitialProgramTocTrackBuilder WithLastFAD(uint LastFAD)
	{
		Size = LastFAD + 1 - StartFAD;
		return this;
	}

	public InitialProgramTrackInfo Build()
	{
		return new InitialProgramTrackInfo(Index, StartFAD, Size, Ctrl);
	}

	public static InitialProgramTocTrackBuilder aTrackWithIndex(int Index)
	{
		return new InitialProgramTocTrackBuilder().WithIndex(Index);
	}
}
