using System;
using System.IO;

namespace GDRomExplorer.ShellDataTransfert;

public class FileDescriptor
{
	public string FileName { get; set; }

	public long FileSize { get; set; }

	public DateTime WriteTime { get; set; }

	public Stream Data { get; set; }

	public bool IsDirectory { get; set; }
}
