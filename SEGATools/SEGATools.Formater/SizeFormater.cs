using System;

namespace SEGATools.Formater;

public static class SizeFormater
{
	public static string ToHumanReadableSize(long Size)
	{
		double num = Convert.ToDouble(Size);
		if (num >= Math.Pow(1024.0, 4.0))
		{
			return Math.Round(num / Math.Pow(1024.0, 4.0), 2) + " TB";
		}
		if (num >= Math.Pow(1024.0, 3.0))
		{
			return Math.Round(num / Math.Pow(1024.0, 3.0), 2) + " GB";
		}
		if (num >= Math.Pow(1024.0, 2.0))
		{
			return Math.Round(num / Math.Pow(1024.0, 2.0), 2) + " MB";
		}
		if (num >= 1024.0)
		{
			return Math.Round(num / 1024.0, 2) + " KB";
		}
		if (num == 0.0)
		{
			return num + " Byte";
		}
		return num + " Bytes";
	}
}
