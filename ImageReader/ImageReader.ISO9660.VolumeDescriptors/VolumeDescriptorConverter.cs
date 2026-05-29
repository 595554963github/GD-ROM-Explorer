using System;
using System.Text;
using ImageReader.ISO9660.DirectoryRecords;

namespace ImageReader.ISO9660.VolumeDescriptors;

public class VolumeDescriptorConverter
{
	private sealed class VolumeDescriptorDateTimeConverter
	{
		private const int DATETIME_SIZE = 17;

		private const int OFFSET_YEAR = 0;

		private const int OFFSET_MONTH = 4;

		private const int OFFSET_DAY = 6;

		private const int OFFSET_HOUR = 8;

		private const int OFFSET_MINUTE = 10;

		private const int OFFSET_SECOND = 12;

		private const int OFFSET_HUNDREDTHS_OF_SECOND = 14;

		private const int OFFSET_TIME_ZONE = 16;

		internal static DateTime? ToDateTime(byte[] buffer, int startIndex)
		{
			if (startIndex < 0 || buffer.Length - startIndex < 17)
			{
				throw new ArgumentOutOfRangeException();
			}
			string @string = Encoding.Default.GetString(buffer, startIndex, 16);
			ushort.TryParse(@string.Substring(0, 4), out var result);
			byte.TryParse(@string.Substring(4, 2), out var result2);
			byte.TryParse(@string.Substring(6, 2), out var result3);
			byte.TryParse(@string.Substring(8, 2), out var result4);
			byte.TryParse(@string.Substring(10, 2), out var result5);
			byte.TryParse(@string.Substring(12, 2), out var result6);
			byte.TryParse(@string.Substring(14, 2), out var result7);
			try
			{
				return new DateTime(result, result2, result3, result4, result5, result6, result7 * 100, DateTimeKind.Local);
			}
			catch (Exception)
			{
				return null;
			}
		}
	}

	private static readonly string STANDARD_IDENTIFIER = "CD001";

	private static readonly byte VOLUME_DESCRIPTOR_VERSION = 1;

	private static readonly byte FILE_STRUCTURE_VERSION = 1;

	private static readonly ushort OFFSET_VOLUME_DESCRIPTOR_TYPE = 0;

	private static readonly ushort OFFSET_STANDARD_IDENTIFIER = 1;

	private static readonly ushort OFFSET_VOLUME_DESCRIPTOR_VERSION = 6;

	private static readonly ushort OFFSET_SYSTEM_IDENTIFIER = 8;

	private static readonly ushort OFFSET_VOLUME_IDENTIFIER = 40;

	private static readonly ushort OFFSET_TYPE_L_VOLUME_SPACE_SIZE = 80;

	private static readonly ushort OFFSET_TYPE_M_VOLUME_SPACE_SIZE = 84;

	private static readonly ushort OFFSET_TYPE_L_VOLUME_SET_SIZE = 120;

	private static readonly ushort OFFSET_TYPE_M_VOLUME_SET_SIZE = 122;

	private static readonly ushort OFFSET_TYPE_L_VOLUME_SEQUENCE_NUMBER = 124;

	private static readonly ushort OFFSET_TYPE_M_VOLUME_SEQUENCE_NUMBER = 126;

	private static readonly ushort OFFSET_TYPE_L_LOGICAL_BLOCK_SIZE = 128;

	private static readonly ushort OFFSET_TYPE_M_LOGICAL_BLOCK_SIZE = 130;

	private static readonly ushort OFFSET_TYPE_L_PATH_TABLE_SIZE = 132;

	private static readonly ushort OFFSET_TYPE_M_PATH_TABLE_SIZE = 136;

	private static readonly ushort OFFSET_TYPE_L_PATH_TABLE = 140;

	private static readonly ushort OFFSET_TYPE_L_OPTIONAL_PATH_TABLE = 144;

	private static readonly ushort OFFSET_TYPE_M_PATH_TABLE = 148;

	private static readonly ushort OFFSET_TYPE_M_OPTIONAL_PATH_TABLE = 152;

	private static readonly ushort OFFSET_ROOT_DIRECTORY_RECORD = 156;

	private static readonly ushort OFFSET_VOLUME_SET_IDENTIFIER = 190;

	private static readonly ushort OFFSET_PUBLISHER_IDENTIFIER = 318;

	private static readonly ushort OFFSET_PREPARER_IDENTIFIER = 446;

	private static readonly ushort OFFSET_APPLICATION_IDENTIFIER = 574;

	private static readonly ushort OFFSET_COPYRIGHT_FILE_IDENTIFIER = 702;

	private static readonly ushort OFFSET_ABSTRACT_FILE_IDENTIFIER = 739;

	private static readonly ushort OFFSET_BIBLIOGRAPHIC_FILE_IDENTIFIER = 776;

	private static readonly ushort OFFSET_VOLUME_CREATION_DATE = 813;

	private static readonly ushort OFFSET_VOLUME_MODIFICATION_DATE = 830;

	private static readonly ushort OFFSET_VOLUME_EXPIRATION_DATE = 847;

	private static readonly ushort OFFSET_VOLUME_EFFECTIVE_DATE = 864;

	private static readonly ushort OFFSET_FILE_STRUCTURE_VERSION = 881;

	public static PrimaryVolumeDescriptor ToPrimaryVolumeDescriptor(byte[] buffer, int startIndex)
	{
		if (startIndex < 0 || buffer.Length - startIndex < VolumeDescriptor.VolumeDescriptorSize)
		{
			throw new ArgumentOutOfRangeException();
		}
		PrimaryVolumeDescriptor primaryVolumeDescriptor = new PrimaryVolumeDescriptor();
		primaryVolumeDescriptor.Type = (VolumeDescriptorType)buffer[startIndex + OFFSET_VOLUME_DESCRIPTOR_TYPE];
		primaryVolumeDescriptor.StandardIdentifier = Encoding.Default.GetString(buffer, startIndex + OFFSET_STANDARD_IDENTIFIER, 5);
		primaryVolumeDescriptor.Version = (sbyte)buffer[startIndex + OFFSET_VOLUME_DESCRIPTOR_VERSION];
		primaryVolumeDescriptor.SystemIdentifier = Encoding.Default.GetString(buffer, startIndex + OFFSET_SYSTEM_IDENTIFIER, 32).Trim();
		primaryVolumeDescriptor.Identifier = Encoding.Default.GetString(buffer, startIndex + OFFSET_VOLUME_IDENTIFIER, 32).Trim();
		primaryVolumeDescriptor.volumeSpaceSizeTypeL = BitConverter.ToUInt32(buffer, startIndex + OFFSET_TYPE_L_VOLUME_SPACE_SIZE);
		primaryVolumeDescriptor.volumeSpaceSizeTypeM = BitConverter.ToUInt32(buffer, startIndex + OFFSET_TYPE_M_VOLUME_SPACE_SIZE);
		primaryVolumeDescriptor.volumeSetSizeTypeL = BitConverter.ToUInt16(buffer, startIndex + OFFSET_TYPE_L_VOLUME_SET_SIZE);
		primaryVolumeDescriptor.VolumeSetSizeTypeM = BitConverter.ToUInt16(buffer, startIndex + OFFSET_TYPE_M_VOLUME_SET_SIZE);
		primaryVolumeDescriptor.volumeSequenceNumberTypeL = BitConverter.ToUInt16(buffer, startIndex + OFFSET_TYPE_L_VOLUME_SEQUENCE_NUMBER);
		primaryVolumeDescriptor.volumeSequenceNumberTypeM = BitConverter.ToUInt16(buffer, startIndex + OFFSET_TYPE_M_VOLUME_SEQUENCE_NUMBER);
		primaryVolumeDescriptor.logicalBlockSizeTypeL = BitConverter.ToUInt16(buffer, startIndex + OFFSET_TYPE_L_LOGICAL_BLOCK_SIZE);
		primaryVolumeDescriptor.logicalBlockSizeTypeM = BitConverter.ToUInt16(buffer, startIndex + OFFSET_TYPE_M_LOGICAL_BLOCK_SIZE);
		primaryVolumeDescriptor.pathTableSizeTypeL = BitConverter.ToUInt32(buffer, startIndex + OFFSET_TYPE_L_PATH_TABLE_SIZE);
		primaryVolumeDescriptor.pathTableSizeTypeM = BitConverter.ToUInt32(buffer, startIndex + OFFSET_TYPE_M_PATH_TABLE_SIZE);
		primaryVolumeDescriptor.pathTableLocationTypeL = BitConverter.ToUInt32(buffer, startIndex + OFFSET_TYPE_L_PATH_TABLE);
		primaryVolumeDescriptor.optionalPathTableLocationTypeL = BitConverter.ToUInt32(buffer, startIndex + OFFSET_TYPE_L_OPTIONAL_PATH_TABLE);
		primaryVolumeDescriptor.pathTableLocationTypeM = BitConverter.ToUInt32(buffer, startIndex + OFFSET_TYPE_M_PATH_TABLE);
		primaryVolumeDescriptor.optionalPathTableLocationTypeM = BitConverter.ToUInt32(buffer, startIndex + OFFSET_TYPE_M_OPTIONAL_PATH_TABLE);
		primaryVolumeDescriptor.SetIdentifier = Encoding.Default.GetString(buffer, startIndex + OFFSET_VOLUME_SET_IDENTIFIER, 128).Trim();
		primaryVolumeDescriptor.PublisherIdentifier = Encoding.Default.GetString(buffer, startIndex + OFFSET_PUBLISHER_IDENTIFIER, 128).Trim();
		primaryVolumeDescriptor.PreparerIdentifier = Encoding.Default.GetString(buffer, startIndex + OFFSET_PREPARER_IDENTIFIER, 128).Trim();
		primaryVolumeDescriptor.ApplicationIdentifier = Encoding.Default.GetString(buffer, startIndex + OFFSET_APPLICATION_IDENTIFIER, 128).Trim();
		primaryVolumeDescriptor.CopyrightFileIdentifier = Encoding.Default.GetString(buffer, startIndex + OFFSET_COPYRIGHT_FILE_IDENTIFIER, 37).Trim();
		primaryVolumeDescriptor.AbstractFileIdentifier = Encoding.Default.GetString(buffer, startIndex + OFFSET_ABSTRACT_FILE_IDENTIFIER, 37).Trim();
		primaryVolumeDescriptor.BibliographicFileIdentifier = Encoding.Default.GetString(buffer, startIndex + OFFSET_BIBLIOGRAPHIC_FILE_IDENTIFIER, 37).Trim();
		primaryVolumeDescriptor.CreationDateTime = VolumeDescriptorDateTimeConverter.ToDateTime(buffer, startIndex + OFFSET_VOLUME_CREATION_DATE);
		primaryVolumeDescriptor.ModificationDateTime = VolumeDescriptorDateTimeConverter.ToDateTime(buffer, startIndex + OFFSET_VOLUME_MODIFICATION_DATE);
		primaryVolumeDescriptor.ExpirationDateTime = VolumeDescriptorDateTimeConverter.ToDateTime(buffer, startIndex + OFFSET_VOLUME_EXPIRATION_DATE);
		primaryVolumeDescriptor.EffectiveDateTime = VolumeDescriptorDateTimeConverter.ToDateTime(buffer, startIndex + OFFSET_VOLUME_EFFECTIVE_DATE);
		primaryVolumeDescriptor.FileStructureVersion = (sbyte)buffer[startIndex + OFFSET_FILE_STRUCTURE_VERSION];
		PrimaryVolumeDescriptor primaryVolumeDescriptor2 = primaryVolumeDescriptor;
		primaryVolumeDescriptor2.rootDirectoryRecord = DirectoryRecordConverter.ToRootDirectoryRecord(buffer, startIndex + OFFSET_ROOT_DIRECTORY_RECORD);
		if (!STANDARD_IDENTIFIER.Equals(primaryVolumeDescriptor2.StandardIdentifier) || primaryVolumeDescriptor2.Type != VolumeDescriptorType.PRIMARY_VOLUME_DESCRIPTOR || primaryVolumeDescriptor2.Version != VOLUME_DESCRIPTOR_VERSION)
		{
			throw new FormatException();
		}
		return primaryVolumeDescriptor2;
	}
}
