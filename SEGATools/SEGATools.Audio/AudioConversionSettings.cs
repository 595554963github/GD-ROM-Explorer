namespace SEGATools.Audio;

public class AudioConversionSettings
{
	public bool RemovePause { get; private set; }

	public short PauseDurationInSeconds => (short)(RemovePause ? 2 : 0);

	public int SamplingRate { get; private set; }

	public short BitsPerSample => 16;

	public short NumberOfChannels { get; private set; }

	private AudioConversionSettings(int SamplingRate, short NumberOfChannels, bool RemovePause)
	{
		this.SamplingRate = SamplingRate;
		this.NumberOfChannels = NumberOfChannels;
		this.RemovePause = RemovePause;
	}

	public static AudioConversionSettings defaultAudioConvOptions()
	{
		return new AudioConversionSettings(44100, 2, RemovePause: false);
	}

	public static AudioConversionSettings newStereoPCMSettings(int SamplingRate, bool RemovePause)
	{
		return new AudioConversionSettings(SamplingRate, 2, RemovePause);
	}

	public static AudioConversionSettings newMonoPCMSettings(int SamplingRate, bool RemovePause)
	{
		return new AudioConversionSettings(SamplingRate, 1, RemovePause);
	}
}
