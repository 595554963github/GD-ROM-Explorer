using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace GDRomExplorer.ShellDataTransfert;

public class StreamWrapper : IStream
{
	private Stream fileStream;

	private string fileName;

	public StreamWrapper(Stream fileStream, string fileName)
	{
		this.fileStream = fileStream;
		this.fileName = fileName;
	}

	public void Read(byte[] pv, int cb, IntPtr pcbRead)
	{
		Marshal.WriteInt32(pcbRead, fileStream.Read(pv, 0, cb));
	}

	public void Seek(long dlibMove, int dwOrigin, IntPtr plibNewPosition)
	{
		Marshal.WriteInt32(plibNewPosition, (int)fileStream.Seek(dlibMove, (SeekOrigin)dwOrigin));
	}

	public void Clone(out IStream ppstm)
	{
		throw new NotImplementedException();
	}

	public void Commit(int grfCommitFlags)
	{
		throw new NotImplementedException();
	}

	public void CopyTo(IStream pstm, long cb, IntPtr pcbRead, IntPtr pcbWritten)
	{
		throw new NotImplementedException();
	}

	public void LockRegion(long libOffset, long cb, int dwLockType)
	{
		throw new NotImplementedException();
	}

	public void Revert()
	{
		throw new NotImplementedException();
	}

	public void SetSize(long libNewSize)
	{
		throw new NotImplementedException();
	}

	public void Stat(out STATSTG pstatstg, int grfStatFlag)
	{
		pstatstg = default(STATSTG);
		pstatstg.type = 2;
		pstatstg.cbSize = fileStream.Length;
		pstatstg.pwcsName = fileName;
	}

	public void UnlockRegion(long libOffset, long cb, int dwLockType)
	{
		throw new NotImplementedException();
	}

	public void Write(byte[] pv, int cb, IntPtr pcbWritten)
	{
		throw new NotImplementedException();
	}
}
