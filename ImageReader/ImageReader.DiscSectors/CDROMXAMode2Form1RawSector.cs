namespace ImageReader.DiscSectors;

public class CDROMXAMode2Form1RawSector : DiscSectorBase
{
	public override int Size => 2352;

	public override int DataOffset => 24;

	public override int DataLength => 2048;
}
