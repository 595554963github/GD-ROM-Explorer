namespace ImageReader.DiscSectors;

public interface IDiscSector
{
	int Size { get; }

	int DataOffset { get; }

	int DataLength { get; }
}
