using System;
using ImageReader.ISO9660.DirectoryRecords;

namespace ImageReader.ISO9660.VolumeDescriptors;

public class PrimaryVolumeDescriptor
{
	internal uint volumeSpaceSizeTypeL;

	internal uint volumeSpaceSizeTypeM;

	internal ushort volumeSetSizeTypeL;

	internal ushort VolumeSetSizeTypeM;

	internal ushort volumeSequenceNumberTypeL;

	internal ushort volumeSequenceNumberTypeM;

	internal ushort logicalBlockSizeTypeL;

	internal ushort logicalBlockSizeTypeM;

	internal uint pathTableSizeTypeL;

	internal uint pathTableSizeTypeM;

	internal uint pathTableLocationTypeL;

	internal uint optionalPathTableLocationTypeL;

	internal uint pathTableLocationTypeM;

	internal uint optionalPathTableLocationTypeM;

	internal DirectoryRecord rootDirectoryRecord;

	public VolumeDescriptorType Type { get; internal set; }

	public string StandardIdentifier { get; internal set; }

	public sbyte Version { get; internal set; }

	public string SystemIdentifier { get; internal set; }

	public string Identifier { get; internal set; }

	public uint SpaceSize
	{
		get
		{
			if (!BitConverter.IsLittleEndian)
			{
				return volumeSpaceSizeTypeM;
			}
			return volumeSpaceSizeTypeL;
		}
	}

	public ushort SetSize
	{
		get
		{
			if (!BitConverter.IsLittleEndian)
			{
				return VolumeSetSizeTypeM;
			}
			return volumeSetSizeTypeL;
		}
	}

	public ushort SequenceNumber
	{
		get
		{
			if (!BitConverter.IsLittleEndian)
			{
				return volumeSequenceNumberTypeM;
			}
			return volumeSequenceNumberTypeL;
		}
	}

	public ushort LogicalBlockSize
	{
		get
		{
			if (!BitConverter.IsLittleEndian)
			{
				return logicalBlockSizeTypeM;
			}
			return logicalBlockSizeTypeL;
		}
	}

	public uint PathTableSize
	{
		get
		{
			if (!BitConverter.IsLittleEndian)
			{
				return pathTableSizeTypeM;
			}
			return pathTableSizeTypeL;
		}
	}

	public uint PathTableLocation
	{
		get
		{
			if (!BitConverter.IsLittleEndian)
			{
				return pathTableLocationTypeM;
			}
			return pathTableLocationTypeL;
		}
	}

	public bool HasOptionalPathTable
	{
		get
		{
			uint num = (BitConverter.IsLittleEndian ? optionalPathTableLocationTypeL : optionalPathTableLocationTypeM);
			return num != 0;
		}
	}

	public uint OptionalPathTableLocation
	{
		get
		{
			if (!BitConverter.IsLittleEndian)
			{
				return optionalPathTableLocationTypeM;
			}
			return optionalPathTableLocationTypeL;
		}
	}

	public DirectoryRecord RootDirectoryRecord => rootDirectoryRecord;

	public string SetIdentifier { get; internal set; }

	public string PublisherIdentifier { get; internal set; }

	public string PreparerIdentifier { get; internal set; }

	public string ApplicationIdentifier { get; internal set; }

	public string CopyrightFileIdentifier { get; internal set; }

	public string AbstractFileIdentifier { get; internal set; }

	public string BibliographicFileIdentifier { get; internal set; }

	public DateTime? CreationDateTime { get; internal set; }

	public DateTime? ModificationDateTime { get; internal set; }

	public DateTime? ExpirationDateTime { get; internal set; }

	public DateTime? EffectiveDateTime { get; internal set; }

	public sbyte FileStructureVersion { get; internal set; }
}
