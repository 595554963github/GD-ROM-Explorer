using System;

namespace SEGATools.Security;

public class InitialProgramUtils
{
	public static int ComputeCRC(string productId, string productVersion)
	{
		int num = 65535;
		string text = productId + productVersion;
		string text2 = text;
		foreach (char c in text2)
		{
			num ^= (int)((uint)c << 8);
			for (int j = 0; j < 8; j++)
			{
				num = (((num & 0x8000) <= 1) ? (num << 1) : ((num << 1) ^ 0x1021));
			}
		}
		return num & 0xFFFF;
	}

	public static byte[] ConvertHexStringToBytes(string hexString)
	{
		byte[] array = new byte[hexString.Length];
		for (int i = 0; i < array.Length; i++)
		{
			try
			{
				array[i] = Convert.ToByte(hexString[i].ToString(), 16);
			}
			catch (Exception)
			{
				array[i] = 0;
			}
		}
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse((Array)array);
		}
		return array;
	}
}
