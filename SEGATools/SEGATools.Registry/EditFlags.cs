using System;

namespace SEGATools.Registry;

[Flags]
public enum EditFlags : uint
{
	None = 0u,
	Exclude = 1u,
	Show = 2u,
	HasExtension = 4u,
	NoEdit = 8u,
	NoRemove = 0x10u,
	NoNewVerb = 0x20u,
	NoEditVerb = 0x40u,
	NoRemoveVerb = 0x80u,
	NoEditDesc = 0x100u,
	NoEditIcon = 0x200u,
	NoEditDflt = 0x400u,
	NoEditVerbCmd = 0x800u,
	NoEditVerbExe = 0x1000u,
	NoDDE = 0x2000u,
	NoEditMIME = 0x8000u,
	OpenIsSafe = 0x10000u,
	AlwaysUnsafe = 0x20000u,
	AlwaysShowExtension = 0x40000u,
	NoRecentDocuments = 0x100000u
}
