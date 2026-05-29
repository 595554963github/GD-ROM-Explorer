using System;

namespace SEGATools.Security;

[Flags]
public enum SupportedExpandedPeripherals
{
	None = 0,
	OtherDevices = 1,
	Vibrator = 2,
	SoundInputPeripheral = 4,
	MemoryCard = 8,
	Unused1 = 0x10,
	Unused2 = 0x20,
	Unused3 = 0x40,
	Unused4 = 0x80
}
