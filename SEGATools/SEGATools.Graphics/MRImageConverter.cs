using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

namespace SEGATools.Graphics;

public class MRImageConverter
{
	private static readonly string MR_ID = "MR";

	private static readonly int MR_HEADER_OFFSET = 2;

	private static readonly int MR_COLOR_PALETTE_OFFSET = MR_HEADER_OFFSET + 28;

	private static readonly int MR_HEADER_MINIMUM_SIZE = 30;

	private static readonly int MR_COLOR_SIZE = 4;

	public static MRImage ToMRImage(byte[] buffer, int startIndex)
	{
		if (startIndex < 0 || buffer.Length - startIndex < MR_HEADER_MINIMUM_SIZE)
		{
			throw new ArgumentOutOfRangeException();
		}
		string @string = Encoding.ASCII.GetString(buffer, startIndex, MR_ID.Length);
		if (!MR_ID.Equals(@string))
		{
			throw new MRImageIdentifierMissingException("Wrong MR file identifier");
		}
		MRImageHeader mRImageHeader = (MRImageHeader)Marshal.PtrToStructure(Marshal.UnsafeAddrOfPinnedArrayElement((Array)buffer, startIndex + MR_HEADER_OFFSET), typeof(MRImageHeader));
		if (mRImageHeader.NumberOfColors == 0 || buffer.Length - startIndex - MR_COLOR_PALETTE_OFFSET < mRImageHeader.NumberOfColors * MR_COLOR_SIZE)
		{
			throw new MRImageDecompressionException("Color palette too big");
		}
		Color[] array = new Color[mRImageHeader.NumberOfColors];
		for (int i = 0; i < array.Length; i++)
		{
			int index = startIndex + MR_COLOR_PALETTE_OFFSET + i * MR_COLOR_SIZE;
			MRImageColor mRImageColor = (MRImageColor)Marshal.PtrToStructure(Marshal.UnsafeAddrOfPinnedArrayElement((Array)buffer, index), typeof(MRImageColor));
			ref Color reference = ref array[i];
			reference = Color.FromArgb(mRImageColor.Alpha, mRImageColor.Red, mRImageColor.Green, mRImageColor.Blue);
		}
		int length = mRImageHeader.Size - mRImageHeader.Offset;
		int startIndex2 = startIndex + mRImageHeader.Offset;
		try
		{
			byte[] array2 = new byte[mRImageHeader.Size];
			Buffer.BlockCopy(buffer, startIndex, array2, 0, array2.Length);
			byte[] pixels = DecompressPixelData(mRImageHeader, array, buffer, startIndex2, length);
			return new MRImage(mRImageHeader, array, pixels, startIndex, array2);
		}
		catch (MRImageUnknownColorException innerException)
		{
			throw new MRImageDecompressionException("Unable to decompress the image", innerException);
		}
		catch (Exception innerException2)
		{
			throw new MRImageDecompressionException("Unable to decompress the image", innerException2);
		}
	}

	private static byte[] DecompressPixelData(MRImageHeader mrHeader, Color[] palette, byte[] buffer, int startIndex, int length)
	{
		int numberOfColors = palette.Length;
		int index = 0;
		int num = mrHeader.Width * mrHeader.Height;
		byte[] array = new byte[num];
		for (int i = startIndex; i < startIndex + length; i++)
		{
			if (buffer[i] < 128)
			{
				byte colorNumber = buffer[i];
				index = decodePixels(array, index, colorNumber, numberOfColors, 1);
			}
			else if (buffer[i] == 129)
			{
				int numberOfPixels = buffer[i + 1];
				byte colorNumber = buffer[i + 2];
				index = decodePixels(array, index, colorNumber, numberOfColors, numberOfPixels);
				i += 2;
			}
			else if (buffer[i] == 130 && buffer[i + 1] >= 128)
			{
				int numberOfPixels = buffer[i + 1] - 128 + 256;
				byte colorNumber = buffer[i + 2];
				index = decodePixels(array, index, colorNumber, numberOfColors, numberOfPixels);
				i += 2;
			}
			else
			{
				int numberOfPixels = buffer[i] - 128;
				byte colorNumber = buffer[i + 1];
				index = decodePixels(array, index, colorNumber, numberOfColors, numberOfPixels);
				i++;
			}
		}
		return array;
	}

	private static int decodePixels(byte[] buffer, int index, byte colorNumber, int numberOfColors, int numberOfPixels)
	{
		for (int i = 0; i < numberOfPixels; i++)
		{
			if (index >= buffer.Length)
			{
				return index;
			}
			if (colorNumber >= numberOfColors)
			{
				if (colorNumber != 154)
				{
					throw MRImageUnknownColorException.anUnknownColor(colorNumber);
				}
				colorNumber = 0;
			}
			buffer[index] = colorNumber;
			index++;
		}
		return index;
	}
}
