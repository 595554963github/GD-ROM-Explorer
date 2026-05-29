namespace ImageReader.DiscSectors;

public class RawSector : DiscSectorBase
{
	public override int Size => 2352;

	public override int DataOffset => 0;

	public override int DataLength => 2352;
}
