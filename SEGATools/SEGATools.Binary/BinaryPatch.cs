using System;
using System.Security.Cryptography;

namespace SEGATools.Binary;

public class BinaryPatch
{
	private static readonly System.Security.Cryptography.HashAlgorithm HashAlgorithm = SHA1.Create();

	public long Offset { get; private set; }

	public byte[] Data { get; private set; }

	public string Hash { get; private set; }

	internal BinaryPatch(long offset, byte[] data)
	{
		Offset = offset;
		Data = data;
		Hash = BitConverter.ToString(HashAlgorithm.ComputeHash(data));
	}

	public BinaryPatch Translate(long OffsetDelta)
	{
		return new BinaryPatch(Offset + OffsetDelta, Data);
	}

	public override string ToString()
	{
		return $"BinaryPatch [Offset=0x{Offset:X}, Hash=0x{Hash}]";
	}

	public override int GetHashCode()
	{
		int num = 1;
		num += 17 * Offset.GetHashCode();
		return num + 31 * Hash.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj == null || (object)GetType() != obj.GetType())
		{
			return false;
		}
		BinaryPatch binaryPatch = (BinaryPatch)obj;
		if (Offset != binaryPatch.Offset)
		{
			return false;
		}
		if (!Hash.Equals(binaryPatch.Hash))
		{
			return false;
		}
		return true;
	}
}
