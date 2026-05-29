namespace ImageReader.DiscSectors;

public class CDROMXAMode2Form1Sector : DiscSectorBase
{
	public override int Size => 2336;

	public override int DataOffset => 8;

	public override int DataLength => 2048;
}
