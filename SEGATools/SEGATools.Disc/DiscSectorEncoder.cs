using System;
using System.ComponentModel;
using System.IO;
using ImageReader.DiscSectors;
using SEGATools.HashAlgorithm;
using SEGATools.UserProcess;

namespace SEGATools.Disc;

public class DiscSectorEncoder : UserProcessBase
{
	private EDC edcEncoder = new EDC();

	private ECC.ECCParityVectorAlgorithm eccPParityEncoder = new ECC.PParity();

	private ECC.ECCParityVectorAlgorithm eccQParityEncoder = new ECC.QParity();

	public DiscSectorEncoder()
	{
	}

	public DiscSectorEncoder(IContainer container)
		: base(container)
	{
	}

	public void EncodeMode1Sectors(System.IO.Stream stream, int[] sectors)
	{
		byte[] array = new byte[DiscSectorCommon.RawSectorSize];
		for (int i = 0; i < sectors.Length; i++)
		{
			UserProcessBase.logger.DebugFormat("修补扇区{0}的EDC和ECC数据", sectors[i]);
			stream.Seek(sectors[i] * DiscSectorCommon.RawSectorSize, SeekOrigin.Begin);
			stream.Read(array, 0, DiscSectorCommon.RawSectorSize);
			ClearErrorDetectionAndCorrectionData(array);
			GenerateEDC(array);
			eccPParityEncoder.ComputeVectors(array);
			eccQParityEncoder.ComputeVectors(array);
			stream.Seek(-DiscSectorCommon.RawSectorSize, SeekOrigin.Current);
			stream.Write(array, 0, array.Length);
		}
	}

	public void GenerateEDC(byte[] sector)
	{
		byte[] array = edcEncoder.ComputeHash(sector, 0, EDC.SECTOR_DATA_LENGTH_FOR_EDC_COMPUTATION);
		Buffer.BlockCopy(array, 0, sector, EDC.EDC_DATA_OFFSET, array.Length);
	}

	public void ClearErrorDetectionAndCorrectionData(byte[] sector)
	{
		for (int i = EDC.EDC_DATA_OFFSET; i < sector.Length; i++)
		{
			sector[i] = 0;
		}
	}
}
