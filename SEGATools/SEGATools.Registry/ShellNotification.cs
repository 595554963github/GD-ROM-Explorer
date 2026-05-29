using System;
using System.Runtime.InteropServices;

namespace SEGATools.Registry;

internal class ShellNotification
{
	[Flags]
	private enum ShellChangeNotificationEvents : uint
	{
		SHCNE_RENAMEITEM = 1u,
		SHCNE_CREATE = 2u,
		SHCNE_DELETE = 4u,
		SHCNE_MKDIR = 8u,
		SHCNE_RMDIR = 0x10u,
		SHCNE_MEDIAINSERTED = 0x20u,
		SHCNE_MEDIAREMOVED = 0x40u,
		SHCNE_DRIVEREMOVED = 0x80u,
		SHCNE_DRIVEADD = 0x100u,
		SHCNE_NETSHARE = 0x200u,
		SHCNE_NETUNSHARE = 0x400u,
		SHCNE_ATTRIBUTES = 0x800u,
		SHCNE_UPDATEDIR = 0x1000u,
		SHCNE_UPDATEITEM = 0x2000u,
		SHCNE_SERVERDISCONNECT = 0x4000u,
		SHCNE_UPDATEIMAGE = 0x8000u,
		SHCNE_DRIVEADDGUI = 0x10000u,
		SHCNE_RENAMEFOLDER = 0x20000u,
		SHCNE_FREESPACE = 0x40000u,
		SHCNE_EXTENDED_EVENT = 0x4000000u,
		SHCNE_ASSOCCHANGED = 0x8000000u,
		SHCNE_DISKEVENTS = 0x2381Fu,
		SHCNE_GLOBALEVENTS = 0xC0581E0u,
		SHCNE_ALLEVENTS = 0x7FFFFFFFu,
		SHCNE_INTERRUPT = 0x80000000u
	}

	private enum ShellChangeNotificationFlags
	{
		SHCNF_IDLIST = 0,
		SHCNF_PATHA = 1,
		SHCNF_PRINTERA = 2,
		SHCNF_DWORD = 3,
		SHCNF_PATHW = 5,
		SHCNF_PRINTERW = 6,
		SHCNF_TYPE = 255,
		SHCNF_FLUSH = 4096,
		SHCNF_FLUSHNOWAIT = 8192
	}

	[DllImport("shell32.dll")]
	private static extern void SHChangeNotify(uint wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

	public static void NotifyOfChange()
	{
		SHChangeNotify(134217728u, 8192u, IntPtr.Zero, IntPtr.Zero);
	}
}
