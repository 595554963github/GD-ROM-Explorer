using System;
using System.Text;
using System.Text.RegularExpressions;

namespace ImageReader.ISO9660.DirectoryRecords;

public class DirectoryRecordConverter
{
	private sealed class DirectoryRecordDateTimeConverter
	{
		private static readonly byte DATETIME_SIZE = 7;

		private static readonly byte OFFSET_YEAR = 0;

		private static readonly byte OFFSET_MONTH = 1;

		private static readonly byte OFFSET_DAY = 2;

		private static readonly byte OFFSET_HOUR = 3;

		private static readonly byte OFFSET_MINUTE = 4;

		private static readonly byte OFFSET_SECOND = 5;

		private static readonly byte OFFSET_TIME_ZONE = 6;

		internal static DateTime? ToDateTime(byte[] buffer, int startIndex)
		{
			if (startIndex < 0 || buffer.Length - startIndex < DATETIME_SIZE)
			{
				throw new ArgumentOutOfRangeException();
			}
			byte b = buffer[startIndex + OFFSET_YEAR];
			byte month = buffer[startIndex + OFFSET_MONTH];
			byte day = buffer[startIndex + OFFSET_DAY];
			byte hour = buffer[startIndex + OFFSET_HOUR];
			byte minute = buffer[startIndex + OFFSET_MINUTE];
			byte second = buffer[startIndex + OFFSET_SECOND];
			try
			{
				return new DateTime(1900 + b, month, day, hour, minute, second, DateTimeKind.Local);
			}
			catch (Exception)
			{
				return null;
			}
		}
	}

	private static readonly byte DIRECTORY_RECORD_MIN_SIZE = 34;

	private static readonly byte OFFSET_RECORD_LENGTH = 0;

	private static readonly byte OFFSET_EXTENDED_ATTRIBUTE_LENGTH = 1;

	private static readonly byte OFFSET_TYPE_L_EXTENT_LOCATION = 2;

	private static readonly byte OFFSET_TYPE_M_EXTENT_LOCATION = 6;

	private static readonly byte OFFSET_TYPE_L_EXTENT_SIZE = 10;

	private static readonly byte OFFSET_TYPE_M_EXTENT_SIZE = 14;

	private static readonly byte OFFSET_DATETIME = 18;

	private static readonly byte OFFSET_FLAGS = 25;

	private static readonly byte OFFSET_INTERLEAVED_FILE_UNIT_SIZE = 26;

	private static readonly byte OFFSET_INTERLEAVED_FILE_GAP_SIZE = 27;

	private static readonly byte OFFSET_TYPE_L_VOLUME_SEQUENCE_NUMBER = 28;

	private static readonly byte OFFSET_TYPE_M_VOLUME_SEQUENCE_NUMBER = 30;

	private static readonly byte OFFSET_FILE_IDENTIFIER_LENGTH = 32;

	private static readonly byte OFFSET_FILE_IDENTIFIER = 33;

	private static readonly Regex VALID_FILENAME = new Regex("[^A-Z0-9._]+", RegexOptions.IgnoreCase);

	public static DirectoryRecord ToDirectoryRecord(byte[] buffer, int startIndex)
	{
		return ToDirectoryRecord(buffer, startIndex, isForRootDirectory: false);
	}

	public static DirectoryRecord ToRootDirectoryRecord(byte[] buffer, int startIndex)
	{
		return ToDirectoryRecord(buffer, startIndex, isForRootDirectory: true);
	}

	private static DirectoryRecord ToDirectoryRecord(byte[] buffer, int startIndex, bool isForRootDirectory)
	{
		byte b = buffer[startIndex + OFFSET_RECORD_LENGTH];
		if (startIndex < 0 || buffer.Length - startIndex < b || b < DIRECTORY_RECORD_MIN_SIZE)
		{
			throw new ArgumentOutOfRangeException();
		}
		DirectoryRecord directoryRecord = new DirectoryRecord();
		directoryRecord.RecordLength = b;
		directoryRecord.extendAttributeLength = buffer[startIndex + OFFSET_EXTENDED_ATTRIBUTE_LENGTH];
		directoryRecord.extentTypeL = BitConverter.ToUInt32(buffer, startIndex + OFFSET_TYPE_L_EXTENT_LOCATION);
		directoryRecord.extentTypeM = BitConverter.ToUInt32(buffer, startIndex + OFFSET_TYPE_M_EXTENT_LOCATION);
		directoryRecord.extentSizeTypeL = BitConverter.ToUInt32(buffer, startIndex + OFFSET_TYPE_L_EXTENT_SIZE);
		directoryRecord.extentSizeTypeM = BitConverter.ToUInt32(buffer, startIndex + OFFSET_TYPE_M_EXTENT_SIZE);
		directoryRecord.RecordingDateTime = DirectoryRecordDateTimeConverter.ToDateTime(buffer, startIndex + OFFSET_DATETIME);
		directoryRecord.Flags = (DirectoryRecordFlags)buffer[startIndex + OFFSET_FLAGS];
		directoryRecord.fileUnitSize = buffer[startIndex + OFFSET_INTERLEAVED_FILE_UNIT_SIZE];
		directoryRecord.fileGapSize = buffer[startIndex + OFFSET_INTERLEAVED_FILE_GAP_SIZE];
		directoryRecord.volumeSequenceNumberTypeL = BitConverter.ToUInt16(buffer, startIndex + OFFSET_TYPE_L_VOLUME_SEQUENCE_NUMBER);
		directoryRecord.volumeSequenceNumberTypeM = BitConverter.ToUInt16(buffer, startIndex + OFFSET_TYPE_M_VOLUME_SEQUENCE_NUMBER);
		byte b2 = buffer[startIndex + OFFSET_FILE_IDENTIFIER_LENGTH];
		if (buffer[startIndex + OFFSET_FILE_IDENTIFIER] == DirectoryRecord.ROOT_OR_SELF_DIRECTORY_FILE_IDENTIFIER)
		{
			if (isForRootDirectory)
			{
				directoryRecord.Name = DirectoryRecord.ROOT_DIRECTORY_NAME;
			}
			else
			{
				directoryRecord.Name = DirectoryRecord.SELF_DIRECTORY_NAME;
			}
		}
		else if (buffer[startIndex + OFFSET_FILE_IDENTIFIER] == DirectoryRecord.PARENT_DIRECTORY_FILE_IDENTIFIER)
		{
			directoryRecord.Name = DirectoryRecord.PARENT_DIRECTORY_NAME;
		}
		else
		{
			if (!directoryRecord.IsDirectory)
			{
				b2 -= 2;
			}
			string @string = Encoding.Default.GetString(buffer, startIndex + OFFSET_FILE_IDENTIFIER, b2);
			directoryRecord.Name = VALID_FILENAME.Replace(@string, "_invalid_");
			directoryRecord.HasValidFileIdentifier = directoryRecord.Name.Equals(@string);
		}
		return directoryRecord;
	}
}
