using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace SEGATools.Graphics;

public class MRImageExporter
{
	public class MRImageFormat
	{
		public bool IsRawMR { get; set; }

		public string Extension { get; set; }

		public string Description { get; set; }

		public ImageFormat Format { get; set; }

		public MRImageFormat(string extension, string description, ImageFormat imageFormat)
		{
			Extension = extension;
			Description = description;
			Format = imageFormat;
			IsRawMR = false;
		}

		public MRImageFormat(string extension, string description)
		{
			Extension = extension;
			Description = description;
			IsRawMR = true;
		}
	}

	private static List<MRImageFormat> supportedMRImageFormats;

	public MRImageExporter()
	{
		if (supportedMRImageFormats == null)
		{
			supportedMRImageFormats = new List<MRImageFormat>();
			supportedMRImageFormats.Add(new MRImageFormat(".mr", "MR image"));
			supportedMRImageFormats.Add(new MRImageFormat(".bmp", "Bitmap image", ImageFormat.Bmp));
			supportedMRImageFormats.Add(new MRImageFormat(".png", "PNG image", ImageFormat.Png));
			supportedMRImageFormats.Add(new MRImageFormat(".jpeg", "JPEG image", ImageFormat.Jpeg));
			supportedMRImageFormats.Add(new MRImageFormat(".gif", "GIF image", ImageFormat.Gif));
		}
	}

	public string CreateSaveFileDialogFilter()
	{
		string text = string.Empty;
		foreach (MRImageFormat supportedMRImageFormat in supportedMRImageFormats)
		{
			string text2 = text;
			text = text2 + "|" + supportedMRImageFormat.Description + "|*" + supportedMRImageFormat.Extension;
		}
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Substring(1);
		}
		return text;
	}

	public MRImageFormat GetMRImageFormatFromFilterIndex(int index)
	{
		if (index < 1 || index > supportedMRImageFormats.Count)
		{
			return null;
		}
		return supportedMRImageFormats[index - 1];
	}

	public MRImageFormat FindMRImageFileFormatForFileExtension(string fileExtension)
	{
		if (string.IsNullOrEmpty(fileExtension))
		{
			return null;
		}
		return supportedMRImageFormats.Find((MRImageFormat mrImageFileFormat) => mrImageFileFormat.Extension.Equals(fileExtension, StringComparison.InvariantCultureIgnoreCase));
	}

	public bool IsImageExtensionSupported(string fileExtension)
	{
		return FindMRImageFileFormatForFileExtension(fileExtension) != null;
	}

	public void Save(MRImage mrImage, string outputFileName, MRImageFormat imageFormat)
	{
		if (imageFormat == null)
		{
			throw new ArgumentException("imageFormat");
		}
		if (imageFormat.IsRawMR)
		{
			byte[] array;
			using (System.IO.Stream stream = mrImage.FileStream)
			{
				array = new byte[stream.Length];
				using FileStream fileStream = new FileStream(outputFileName, FileMode.OpenOrCreate);
				stream.Read(array, 0, array.Length);
				fileStream.Write(array, 0, array.Length);
			}
			array = null;
		}
		else
		{
			((Image)mrImage.ToBitmap()).Save(outputFileName, imageFormat.Format);
		}
	}
}
