namespace ImageReader.DiscSectors;

public class CDROMMode1RawSector : DiscSectorBase
{
	public override int Size => 2352;

	public override int DataOffset => 16;

	public override int DataLength => 2048;
}
