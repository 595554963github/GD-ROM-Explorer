using System;

namespace SEGATools.Security;

[Flags]
public enum SupportedPeripherals
{
	None = 0,
	Unused1 = 1,
	Keyboard = 2,
	Gun = 4,
	Mouse = 8,
	Unused2 = 0x10,
	Unused3 = 0x20,
	Unused4 = 0x40,
	Unused5 = 0x80
}
