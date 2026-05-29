using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace SEGATools.Graphics;

public class MRImage
{
	private MRImageHeader header;

	private Bitmap imageBitmap;

	public Size ImageSize => new Size(header.Width, header.Height);

	public int UncompressedSize => Pixels.Length;

	public int FileSize => header.Size;

	public int CompressedSize => header.Size - header.Offset;

	public float CompressionRatio => (float)UncompressedSize / (float)CompressedSize;

	public int Offset { get; private set; }

	public byte[] Pixels { get; private set; }

	public Color[] ColorPalette { get; private set; }

	private byte[] RawData { get; set; }

	public System.IO.Stream FileStream => new MemoryStream(RawData, 0, RawData.Length, writable: false);

	internal MRImage(MRImageHeader header, Color[] colorPalette, byte[] pixels, int offset, byte[] rawData)
	{
		this.header = header;
		ColorPalette = colorPalette;
		Pixels = pixels;
		Offset = offset;
		RawData = rawData;
		ToBitmap();
	}

	private byte GetPixel(int x, int y)
	{
		return Pixels[y * header.Width + x];
	}

	private Color GetColorForPixel(int x, int y)
	{
		byte pixel = GetPixel(x, y);
		return ColorPalette[pixel];
	}

	public Bitmap ToBitmap()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (imageBitmap != null)
		{
			return imageBitmap;
		}
		Bitmap val = new Bitmap(ImageSize.Width, ImageSize.Height, (PixelFormat)137224);
		for (int i = 0; i < ((Image)val).Height; i++)
		{
			for (int j = 0; j < ((Image)val).Width; j++)
			{
				Color colorForPixel = GetColorForPixel(j, i);
				val.SetPixel(j, i, colorForPixel);
			}
		}
		imageBitmap = val;
		return val;
	}
}
