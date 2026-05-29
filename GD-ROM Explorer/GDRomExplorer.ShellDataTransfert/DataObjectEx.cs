using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Windows.Forms;

namespace GDRomExplorer.ShellDataTransfert;

public class DataObjectEx : DataObject, System.Runtime.InteropServices.ComTypes.IDataObject
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
	private struct FILEDESCRIPTOR
	{
		public uint dwFlags;

		public Guid clsid;

		public Size sizel;

		public Point pointl;

		public uint dwFileAttributes;

		public FILETIME ftCreationTime;

		public FILETIME ftLastAccessTime;

		public FILETIME ftLastWriteTime;

		public uint nFileSizeHigh;

		public uint nFileSizeLow;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string cFileName;
	}

	private static readonly TYMED[] ALLOWED_TYMEDS = new TYMED[5]
	{
		TYMED.TYMED_HGLOBAL,
		TYMED.TYMED_ISTREAM,
		TYMED.TYMED_ENHMF,
		TYMED.TYMED_MFPICT,
		TYMED.TYMED_GDI
	};

	private FileDescriptor[] fileDescriptors;

	private int fileDescriptorIndex;

	public void SetItems(FileDescriptor[] FileDescriptors)
	{
		fileDescriptors = FileDescriptors;
		((DataObject)this).SetData("FileGroupDescriptorW", (object)null);
		((DataObject)this).SetData("FileContents", (object)null);
		((DataObject)this).SetData("Performed DropEffect", (object)null);
	}

	public override object GetData(string format, bool autoConvert)
	{
		if (string.Compare(format, "FileGroupDescriptorW", StringComparison.OrdinalIgnoreCase) == 0 && fileDescriptors != null)
		{
			((DataObject)this).SetData("FileGroupDescriptorW", (object)GetFileDescriptor(fileDescriptors));
		}
		else if (string.Compare(format, "FileContents", StringComparison.OrdinalIgnoreCase) == 0)
		{
			((DataObject)this).SetData("FileContents", (object)GetFileContents(fileDescriptors, fileDescriptorIndex));
		}
		else
		{
			string.Compare(format, "Performed DropEffect", StringComparison.OrdinalIgnoreCase);
		}
		return ((DataObject)this).GetData(format, autoConvert);
	}

	void System.Runtime.InteropServices.ComTypes.IDataObject.GetData(ref FORMATETC formatetc, out STGMEDIUM medium)
	{
		if (formatetc.cfFormat == (short)DataFormats.GetFormat("FileContents").Id)
		{
			fileDescriptorIndex = formatetc.lindex;
		}
		medium = default(STGMEDIUM);
		if (GetTymedUseable(formatetc.tymed))
		{
			if ((formatetc.tymed & TYMED.TYMED_ISTREAM) != 0)
			{
				medium.tymed = TYMED.TYMED_ISTREAM;
				medium.unionmember = IntPtr.Zero;
				IStream fileContents = GetFileContents(fileDescriptors, fileDescriptorIndex);
				if (fileContents != null)
				{
					medium.unionmember = Marshal.GetComInterfaceForObject(fileContents, typeof(IStream));
				}
			}
			else
			{
				medium.tymed = formatetc.tymed;
				((System.Runtime.InteropServices.ComTypes.IDataObject)this).GetDataHere(ref formatetc, ref medium);
			}
		}
		else
		{
			Marshal.ThrowExceptionForHR(-2147221399);
		}
	}

	private static bool GetTymedUseable(TYMED tymed)
	{
		for (int i = 0; i < ALLOWED_TYMEDS.Length; i++)
		{
			if ((tymed & ALLOWED_TYMEDS[i]) != 0)
			{
				return true;
			}
		}
		return false;
	}

	private MemoryStream GetFileDescriptor(FileDescriptor[] FileDescriptors)
	{
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.Write(BitConverter.GetBytes(FileDescriptors.Length), 0, 4);
		FILEDESCRIPTOR fILEDESCRIPTOR = default(FILEDESCRIPTOR);
		foreach (FileDescriptor fileDescriptor in FileDescriptors)
		{
			fILEDESCRIPTOR.cFileName = fileDescriptor.FileName;
			fILEDESCRIPTOR.dwFlags = 16384u;
			fILEDESCRIPTOR.dwFlags |= 68u;
			fILEDESCRIPTOR.dwFlags |= 56u;
			fILEDESCRIPTOR.dwFileAttributes = (fileDescriptor.IsDirectory ? 16u : 128u);
			long num = fileDescriptor.WriteTime.ToFileTime();
			FILETIME ftLastWriteTime = default(FILETIME);
			ftLastWriteTime.dwLowDateTime = (int)(num & 0xFFFFFFFFu);
			ftLastWriteTime.dwHighDateTime = (int)(num >> 32);
			fILEDESCRIPTOR.ftCreationTime = (fILEDESCRIPTOR.ftLastWriteTime = ftLastWriteTime);
			fILEDESCRIPTOR.nFileSizeHigh = (uint)(fileDescriptor.FileSize >> 32);
			fILEDESCRIPTOR.nFileSizeLow = (uint)(fileDescriptor.FileSize & 0xFFFFFFFFu);
			int num2 = Marshal.SizeOf((object)fILEDESCRIPTOR);
			IntPtr intPtr = Marshal.AllocHGlobal(num2);
			Marshal.StructureToPtr((object)fILEDESCRIPTOR, intPtr, fDeleteOld: true);
			byte[] array = new byte[num2];
			Marshal.Copy(intPtr, array, 0, num2);
			Marshal.FreeHGlobal(intPtr);
			memoryStream.Write(array, 0, array.Length);
		}
		return memoryStream;
	}

	private IStream GetFileContents(FileDescriptor[] FileDescriptors, int FileNumber)
	{
		if (FileNumber >= FileDescriptors.Length || FileDescriptors[FileNumber].Data == null)
		{
			return null;
		}
		return new StreamWrapper(FileDescriptors[FileNumber].Data, FileDescriptors[FileNumber].FileName);
	}
}
