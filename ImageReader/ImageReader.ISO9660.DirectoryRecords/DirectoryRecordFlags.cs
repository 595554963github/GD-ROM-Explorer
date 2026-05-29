using System;

namespace ImageReader.ISO9660.DirectoryRecords;

[Flags]
public enum DirectoryRecordFlags : byte
{
	NONE = 0,
	HIDDEN_FILE = 1,
	DIRECTORY = 2,
	ASSOCIATED_FILE = 4,
	EXTENDED_ATTRIBUTE_RECORD = 8,
	OWNER_AND_GROUP_PERMISSIONS = 0xF,
	RESERVED_FLAGS = 0x30,
	NOT_FINAL_RECORD = 0x40,
	ANY = byte.MaxValue
}
