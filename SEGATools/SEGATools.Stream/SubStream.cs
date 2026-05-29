using System;
using System.IO;

namespace SEGATools.Stream;

public class SubStream : System.IO.Stream
{
	private System.IO.Stream sourceStream;

	private long startOffset;

	private long length;

	private bool disposeSourceStream;

	private bool disposed;

	public override bool CanWrite
	{
		get
		{
			if (!disposed)
			{
				if (sourceStream != null)
				{
					return sourceStream.CanWrite;
				}
				return false;
			}
			return false;
		}
	}

	public override bool CanSeek
	{
		get
		{
			if (!disposed)
			{
				if (sourceStream != null)
				{
					return sourceStream.CanSeek;
				}
				return false;
			}
			return false;
		}
	}

	public override bool CanRead
	{
		get
		{
			if (!disposed)
			{
				if (sourceStream != null)
				{
					return sourceStream.CanRead;
				}
				return false;
			}
			return false;
		}
	}

	public override long Length => length;

	public override long Position
	{
		get
		{
			return sourceStream.Position - startOffset;
		}
		set
		{
			Seek(value, SeekOrigin.Begin);
		}
	}

	public SubStream(System.IO.Stream source, long offset, long length, bool autoReleaseSource)
	{
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (length < 0)
		{
			throw new ArgumentOutOfRangeException("length");
		}
		disposed = false;
		sourceStream = source;
		startOffset = offset;
		this.length = length;
		disposeSourceStream = autoReleaseSource;
		Seek(0L, SeekOrigin.Begin);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		CheckCanSeek();
		return origin switch
		{
			SeekOrigin.Begin => sourceStream.Seek(startOffset + offset, origin) - startOffset, 
			SeekOrigin.Current => sourceStream.Seek(offset, origin) - startOffset, 
			SeekOrigin.End => sourceStream.Seek(startOffset + length + offset, SeekOrigin.Begin) - startOffset, 
			_ => throw new ArgumentException($"无效的来源\"{origin}\":只有开始、当前和结束是有效的值", "origin"), 
		};
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		CheckBufferArguments(buffer, offset, count);
		CheckCanRead();
		int count2 = (int)Math.Min(count, startOffset + length - Position);
		return sourceStream.Read(buffer, offset, count2);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		CheckBufferArguments(buffer, offset, count);
		CheckCanWrite();
		if (Length - Position < count)
		{
			throw new ArgumentException();
		}
		sourceStream.Write(buffer, offset, count);
	}

	public override void WriteByte(byte value)
	{
		CheckCanWrite();
		if (Length - Position < 1)
		{
			throw new ArgumentException();
		}
		sourceStream.WriteByte(value);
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

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	private void CheckBufferArguments(byte[] buffer, int offset, int count)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (offset + count > buffer.Length)
		{
			throw new ArgumentException();
		}
	}

	private void CheckCanWrite()
	{
		if (!CanWrite)
		{
			throw new NotSupportedException();
		}
		if (disposed)
		{
			throw new ObjectDisposedException("SubStream");
		}
	}

	private void CheckCanRead()
	{
		if (!CanRead)
		{
			throw new NotSupportedException();
		}
		if (disposed)
		{
			throw new ObjectDisposedException("SubStream");
		}
	}

	private void CheckCanSeek()
	{
		if (!CanSeek)
		{
			throw new NotSupportedException();
		}
		if (disposed)
		{
			throw new ObjectDisposedException("SubStream");
		}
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
