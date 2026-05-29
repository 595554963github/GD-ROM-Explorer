using System;

namespace SEGATools.Security;

[Flags]
public enum SupportedButtons
{
	None = 0,
	StartABDirections = 1,
	CButton = 2,
	DButton = 4,
	XButton = 8,
	Unused1 = 0x10,
	Unused2 = 0x20,
	Unused3 = 0x40,
	Unused4 = 0x80,
	YButton = 0x100,
	ZButton = 0x200,
	ExpandedDirectionButtons = 0x400,
	AnalogRTrigger = 0x800,
	Unused5 = 0x1000,
	Unused6 = 0x2000,
	Unused7 = 0x4000,
	Unused8 = 0x8000,
	AnalogLTrigger = 0x10000,
	AnalogHorizontalController = 0x20000,
	AnalogVerticalController = 0x40000,
	ExpandedAnalogHorizontal = 0x80000,
	Unused9 = 0x100000,
	Unused10 = 0x200000,
	Unused11 = 0x400000,
	Unused12 = 0x800000,
	ExpandedAnalogVertical = 0x1000000,
	Unused13 = 0x2000000,
	Unused14 = 0x4000000,
	Unused15 = 0x8000000,
	Unused16 = 0x10000000,
	Unused17 = 0x20000000,
	Unused18 = 0x40000000,
	Unused19 = int.MinValue
}
