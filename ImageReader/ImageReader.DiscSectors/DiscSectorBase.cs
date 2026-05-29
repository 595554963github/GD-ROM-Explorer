using System;

namespace ImageReader.DiscSectors;

public abstract class DiscSectorBase : IDiscSector
{
	public virtual int Size
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual int DataOffset
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual int DataLength
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (this == obj)
		{
			return true;
		}
		if (!(obj is IDiscSector))
		{
			return false;
		}
		IDiscSector discSector = obj as IDiscSector;
		if (Size != discSector.Size)
		{
			return false;
		}
		if (DataOffset != discSector.DataOffset)
		{
			return false;
		}
		if (DataLength != discSector.DataLength)
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		int num = 17;
		num = num * 23 + Size;
		num = num * 23 + DataOffset;
		return num * 23 + DataLength;
	}
}
