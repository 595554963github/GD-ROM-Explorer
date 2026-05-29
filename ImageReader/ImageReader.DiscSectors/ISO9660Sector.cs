namespace ImageReader.DiscSectors;

public class ISO9660Sector : DiscSectorBase
{
	public override int Size => 2048;

	public override int DataOffset => 0;

	public override int DataLength => 2048;
}
