using System;

namespace SEGATools.Audio;

internal class CanonicalWaveHeader
{
	private const short HEADERSIZE = 44;

	private const int _chunkID = 1179011410;

	private const int _remainingSize = 20;

	private const int _format = 1163280727;

	private const int _subChunk1ID = 544501094;

	private const int _subChunk1Size = 16;

	private const short _audioFormat = 1;

	private const int _subChunk2ID = 1635017060;

	private int _subChunk2Size;

	private bool sampleDataInitialized;

	public short Size => 44;

	public int ChunkID => 1179011410;

	public int ChunkSize => 36 + SubChunk2Size;

	public int Format => 1163280727;

	public int SubChunk1ID => 544501094;

	public int SubChunk1Size => 16;

	public short AudioFormat => 1;

	public short NumberOfChannels { get; private set; }

	public int SampleRate { get; private set; }

	public int ByteRate => SampleRate * NumberOfChannels * (BitsPerSample / 8);

	public short BlockAlign => (short)(NumberOfChannels * (BitsPerSample / 8));

	public short BitsPerSample { get; private set; }

	public int SubChunk2ID => 1635017060;

	public int SubChunk2Size
	{
		get
		{
			return _subChunk2Size;
		}
		set
		{
			_subChunk2Size = value;
			sampleDataInitialized = true;
		}
	}

	public CanonicalWaveHeader(short numberOfChannels, int sampleRate, short bitsPerSample, int? sampleDataSize)
	{
		NumberOfChannels = numberOfChannels;
		SampleRate = sampleRate;
		BitsPerSample = bitsPerSample;
		if (sampleDataSize.HasValue)
		{
			sampleDataInitialized = true;
			SubChunk2Size = sampleDataSize.Value;
		}
	}

	public byte[] ToByteArray()
	{
		if (!sampleDataInitialized)
		{
			throw new UninitialiedSampleDataSizeException("样本数据大小(SubChank2Size属性)尚未初始化.");
		}
		byte[] array = new byte[44];
		BitConverter.GetBytes(ChunkID).CopyTo(array, 0);
		BitConverter.GetBytes(ChunkSize).CopyTo(array, 4);
		BitConverter.GetBytes(Format).CopyTo(array, 8);
		BitConverter.GetBytes(SubChunk1ID).CopyTo(array, 12);
		BitConverter.GetBytes(SubChunk1Size).CopyTo(array, 16);
		BitConverter.GetBytes(AudioFormat).CopyTo(array, 20);
		BitConverter.GetBytes(NumberOfChannels).CopyTo(array, 22);
		BitConverter.GetBytes(SampleRate).CopyTo(array, 24);
		BitConverter.GetBytes(ByteRate).CopyTo(array, 28);
		BitConverter.GetBytes(BlockAlign).CopyTo(array, 32);
		BitConverter.GetBytes(BitsPerSample).CopyTo(array, 34);
		BitConverter.GetBytes(SubChunk2ID).CopyTo(array, 36);
		BitConverter.GetBytes(SubChunk2Size).CopyTo(array, 40);
		return array;
	}

	public static CanonicalWaveHeader FromByteArray(byte[] headerArray)
	{
		short numberOfChannels = BitConverter.ToInt16(headerArray, 22);
		int sampleRate = BitConverter.ToInt32(headerArray, 24);
		short bitsPerSample = BitConverter.ToInt16(headerArray, 34);
		int value = BitConverter.ToInt32(headerArray, 40);
		return new CanonicalWaveHeader(numberOfChannels, sampleRate, bitsPerSample, value);
	}
}
