using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace SEGATools.Encrypt;

public class DESKey
{
	private static readonly byte[] DEFAULT_NAOMI_IV;

	private static readonly Regex VALID_KEY_STRING;

	public byte[] Key { get; private set; }

	public byte[] IV => DEFAULT_NAOMI_IV;

	public ICryptoTransform DecryptionCryptoTransform { get; private set; }

	public ICryptoTransform EncryptionCryptoTransform { get; private set; }

	public string KeyString => string.Format("{7:X}{6:X}{5:X}{4:X}{3:X}{2:X}{1:X}{0:X}", Key[0], Key[1], Key[2], Key[3], Key[4], Key[5], Key[6], Key[7]);

	private DESKey(byte[] Key, ICryptoTransform encryptionCryptoTransform, ICryptoTransform decryptionCryptoTransform)
	{
		this.Key = Key;
		EncryptionCryptoTransform = encryptionCryptoTransform;
		DecryptionCryptoTransform = decryptionCryptoTransform;
	}

	public override string ToString()
	{
		return $"DESKey: 0x{KeyString}";
	}

	public static DESKey Parse(string key)
	{
		byte[] array = new byte[key.Length / 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (byte)(((key[2 * i] > 'F') ? (key[2 * i] - 87) : ((key[2 * i] > '9') ? (key[2 * i] - 55) : (key[2 * i] - 48))) << 4);
			array[i] |= (byte)((key[2 * i + 1] > 'F') ? (key[2 * i + 1] - 87) : ((key[2 * i + 1] > '9') ? (key[2 * i + 1] - 55) : (key[2 * i + 1] - 48)));
		}
		if (BitConverter.IsLittleEndian)
		{
			Array.Reverse((Array)array);
		}
		DES dES = new DESCryptoServiceProvider();
		dES.KeySize = 64;
		dES.Padding = PaddingMode.None;
		dES.Mode = CipherMode.ECB;
		ICryptoTransform encryptionCryptoTransform = dES.CreateEncryptor(array, DEFAULT_NAOMI_IV);
		ICryptoTransform decryptionCryptoTransform = dES.CreateDecryptor(array, DEFAULT_NAOMI_IV);
		return new DESKey(array, encryptionCryptoTransform, decryptionCryptoTransform);
	}

	public static bool TryParse(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		string text = key.Trim();
		if (!VALID_KEY_STRING.Match(text).Success)
		{
			return false;
		}
		try
		{
			Parse(text);
			return true;
		}
		catch (CryptographicException)
		{
			return false;
		}
	}

	static DESKey()
	{
		byte[] dEFAULT_NAOMI_IV = new byte[8];
		DEFAULT_NAOMI_IV = dEFAULT_NAOMI_IV;
		VALID_KEY_STRING = new Regex("[a-f0-9]{16}", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}
}
