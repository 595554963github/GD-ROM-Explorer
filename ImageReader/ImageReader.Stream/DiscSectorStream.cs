using System;
using System.IO;
using ImageReader.DiscSectors;

namespace ImageReader.Stream;

public class DiscSectorStream : System.IO.Stream
{
	private System.IO.Stream sourceStream;

	private IDiscSector sector;

	private long absStartAddress;

	private long absEndAddress;

	private bool disposed;

	private bool disposeSourceStream;

	public override bool CanRead
	{
		get
		{
			if (!disposed)
			{
				return sourceStream.CanRead;
			}
			return false;
		}
	}

	public override bool CanTimeout
	{
		get
		{
			if (!disposed)
			{
				return sourceStream.CanTimeout;
			}
			return true;
		}
	}

	public override bool CanSeek
	{
		get
		{
			if (!disposed)
			{
				return sourceStream.CanSeek;
			}
			return false;
		}
	}

	public override bool CanWrite
	{
		get
		{
			if (!disposed)
			{
				return sourceStream.CanWrite;
			}
			return false;
		}
	}

	public override long Length => PhysicalToLogical(absEndAddress - absStartAddress);

	public override long Position
	{
		get
		{
			return PhysicalToLogical(sourceStream.Position - absStartAddress);
		}
		set
		{
			Seek(value, SeekOrigin.Begin);
		}
	}

	public DiscSectorStream(System.IO.Stream source, IDiscSector sector, uint extent, uint size, bool autoReleaseSource)
	{
		disposed = false;
		if (size > int.MaxValue)
		{
			throw new ArgumentException($"无效的尺寸:不支持尺寸大于{int.MaxValue}的文件", "size");
		}
		if (size > uint.MaxValue)
		{
			throw new ArgumentException($"无效的尺寸:ISO 9660格式光盘上的文件大小不能大于{uint.MaxValue}", "size");
		}
		if (!source.CanSeek)
		{
			throw new ArgumentException($"无效的基流:仅支持可查找的流", "baseStream");
		}
		this.sector = sector;
		sourceStream = source;
		absStartAddress = extent * sector.Size;
		absEndAddress = absStartAddress + LogicalToPhysical(size);
		disposeSourceStream = autoReleaseSource;
		Seek(0L, SeekOrigin.Begin);
	}

	public DiscSectorStream(string isoFile, IDiscSector sector, uint extent, uint size)
		: this(new FileStream(isoFile, FileMode.Open, FileAccess.Read, FileShare.Read), sector, extent, size, autoReleaseSource: true)
	{
	}

	public DiscSectorStream(System.IO.Stream source, IDiscSector sector)
		: this(source, sector, 0u, 0u, autoReleaseSource: true)
	{
		absEndAddress = absStartAddress + source.Length;
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		long num = PhysicalToLogical(sourceStream.Position - absStartAddress);
		long num2 = Math.Min(count, Length - num);
		long num3 = num2 / sector.DataLength;
		long num4 = num2 % sector.DataLength;
		int num5 = 0;
		if (buffer.Length - offset < num3 * sector.DataLength + num4)
		{
			throw new ArgumentOutOfRangeException("缓冲区太小");
		}
		if (num3 > 0)
		{
			num5 += ReadSector(buffer, offset, num3);
		}
		if (num4 > 0)
		{
			if (sourceStream.Position % sector.Size == 0)
			{
				sourceStream.Seek(sector.DataOffset, SeekOrigin.Current);
			}
			num5 += sourceStream.Read(buffer, Convert.ToInt32(num3 * sector.DataLength), (int)num4);
		}
		return num5;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		if (buffer.Length - offset < count)
		{
			throw new ArgumentOutOfRangeException("缓冲区太小");
		}
		long num = PhysicalToLogical(sourceStream.Position - absStartAddress);
		long num2 = Math.Min(count, Length - num);
		long num3 = num2 / sector.DataLength;
		long num4 = num2 % sector.DataLength;
		long num5 = 0L;
		if (num3 > 0)
		{
			num5 += WriteSector(buffer, offset, num3);
		}
		if (num4 > 0)
		{
			if (num3 > 0 || sourceStream.Position == absStartAddress)
			{
				sourceStream.Seek(sector.DataOffset, SeekOrigin.Current);
			}
			sourceStream.Write(buffer, Convert.ToInt32(num3 * sector.DataLength), (int)num4);
			num5 += num4;
		}
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		long num = 0L;
		switch (origin)
		{
		case SeekOrigin.Begin:
			if (offset >= 0 && offset <= Length)
			{
				num = absStartAddress + LogicalToPhysical(offset);
				break;
			}
			throw new ArgumentException(string.Format("从1}查找时必须在(0, {0})范围内", Length, SeekOrigin.Begin), "offset");
		case SeekOrigin.Current:
		{
			long num2 = PhysicalToLogical(sourceStream.Position - absStartAddress);
			if ((offset <= 0 && num2 + offset >= 0) || (offset >= 0 && num2 + offset <= Length))
			{
				long logicalAddress = num2 + offset;
				num = LogicalToPhysical(logicalAddress) - (sourceStream.Position - absStartAddress);
				break;
			}
			string message = string.Format("must be in range of (0, {0}) or (-{0}, 0) when seeking from {1}", Length, SeekOrigin.Current);
			throw new ArgumentException(message, "offset");
		}
		case SeekOrigin.End:
			if (offset <= 0 && Length + offset >= 0)
			{
				num = absStartAddress + LogicalToPhysical(Length + offset);
				origin = SeekOrigin.Begin;
				break;
			}
			throw new ArgumentException($"must be in range of (-{Length}, 0) when seeking from {SeekOrigin.End}", "offset");
		default:
			throw new ArgumentException();
		}
		return PhysicalToLogical(sourceStream.Seek(num, origin) - absStartAddress);
	}

	public override void Close()
	{
		if (sourceStream != null && disposeSourceStream)
		{
			sourceStream.Close();
		}
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void WriteByte(byte value)
	{
		throw new NotSupportedException();
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	private long LogicalToPhysical(long logicalAddress)
	{
		long num = logicalAddress / sector.DataLength;
		long num2 = logicalAddress % sector.DataLength;
		if (num2 != 0)
		{
			num2 += sector.DataOffset;
		}
		return num * sector.Size + num2;
	}

	private long PhysicalToLogical(long physicalAddress)
	{
		long num = physicalAddress % sector.Size;
		long num2 = physicalAddress / sector.Size;
		if (num != 0)
		{
			_ = $"指定的绝对地址{physicalAddress}超出流的逻辑范围";
			num -= sector.DataOffset;
		}
		return num2 * sector.DataLength + num;
	}

	private int ReadSector(byte[] buffer, int offset, long sectors)
	{
		int num = 0;
		byte[] array = new byte[sector.Size];
		for (int i = 0; i < sectors; i++)
		{
			sourceStream.Read(array, 0, array.Length);
			Buffer.BlockCopy(array, sector.DataOffset, buffer, offset + i * sector.DataLength, sector.DataLength);
			num += sector.DataLength;
		}
		array = null;
		return num;
	}

	private int WriteSector(byte[] buffer, int offset, long sectors)
	{
		int num = 0;
		for (int i = 0; i < sectors; i++)
		{
			sourceStream.Seek(sector.DataOffset, SeekOrigin.Current);
			sourceStream.Write(buffer, offset + i * sector.DataLength, sector.DataLength);
			sourceStream.Seek(sector.Size - sector.DataOffset, SeekOrigin.Current);
			num += sector.DataLength;
		}
		return num;
	}

	public new virtual void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected new virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (disposing)
			{
				Close();
			}
			disposed = true;
		}
	}
}
