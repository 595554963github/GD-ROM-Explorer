using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using ImageReader.DiscSectors;
using ImageReader.ImageReader;
using ImageReader.Stream;
using SEGATools.Security;

namespace SEGATools.DiscFileSystem;

public class GenericImageConverter : IDiscFileSystemConverter
{
	private class TrackFile
	{
		public int Index { get; private set; }

		public long Length { get; private set; }

		public string FileName { get; private set; }

		public TrackFile(int index, string fileName)
		{
			Index = index;
			FileName = fileName;
			Length = new FileInfo(fileName).Length;
		}
	}

	private static readonly Regex FIND_NEXT_FILE = new Regex("^(?<prefix>.*)(?<index>[0-9]{2}?)$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	private static readonly int INVALID_FILE_INDEX = -1;

	private static readonly int DEFAULT_FILE_INDEX = 1;

	private IDiscSector discSector;

	public GenericImageConverter(IDiscSector discSector)
	{
		this.discSector = discSector;
	}

	public IDiscFileSystem ToDiscFileSystem(string imageFileName)
	{
		InitialProgram initialProgram = GetInitialProgram(imageFileName, discSector);
		List<IDiscTrack> list = new List<IDiscTrack>();
		int num = GetIndexFromFileName(imageFileName);
		if (num == INVALID_FILE_INDEX)
		{
			num = DEFAULT_FILE_INDEX;
		}
		TrackFile trackFile = new TrackFile(num, imageFileName);
		uint num2 = 0u;
		if (ContainsNonEmptyISO9660FileSystem(trackFile, num2))
		{
			IDiscTrack item = new DiscTrack(trackFile.FileName, 0L, trackFile.Length, num2, trackFile.Index, TrackModeType.Data, discSector);
			list.Add(item);
		}
		else if (initialProgram != null && initialProgram.TableOfContent != null && ContainsNonEmptyISO9660FileSystem(trackFile, initialProgram.TableOfContent.FirstTrack.FrameAddress))
		{
			num2 = initialProgram.TableOfContent.FirstTrack.FrameAddress;
			IDiscTrack item = new DiscTrack(trackFile.FileName, 0L, trackFile.Length, num2, trackFile.Index, TrackModeType.Data, discSector);
			list.Add(item);
			TrackFile trackFile2 = FindNextImageFile(imageFileName);
			if (initialProgram.TableOfContent.HasSplitedDataTracks && trackFile2 != null)
			{
				item = new DiscTrack(trackFile2.FileName, 0L, trackFile2.Length, initialProgram.TableOfContent.LastTrack.FrameAddress, trackFile2.Index, TrackModeType.Data, discSector);
				list.Add(item);
			}
		}
		IDiscSession item2 = new DiscSession(1, string.Format(DiscSession.DEFAULT_SESSION_NAME_WITH_FORMAT, 1), list);
		List<IDiscSession> list2 = new List<IDiscSession>();
		list2.Add(item2);
		bool supportCueSheet = list.Count == 1;
		return new DiscFileSystem(imageFileName, list2, supportDataExtraction: true, supportCueSheet);
	}

	private bool ContainsNonEmptyISO9660FileSystem(TrackFile trackFile, uint lba)
	{
		IDiscTrack discTrack = new DiscTrack(trackFile.FileName, 0L, trackFile.Length, lba, trackFile.Index, TrackModeType.Data, discSector);
		using (DiscImageReader discImageReader = new DiscImageReader())
		{
			try
			{
				discImageReader.Open(discTrack.FileInputStream, discTrack.LogicalBlockAddress, discSector);
				return discImageReader.RootDirectoryRecord.UsedSpace != 0;
			}
			catch (DiscImageReaderException)
			{
			}
		}
		return false;
	}

	private InitialProgram GetInitialProgram(string imageFileName, IDiscSector sector)
	{
		try
		{
			byte[] array;
			using (DiscSectorStream discSectorStream = new DiscSectorStream(imageFileName, sector, 0u, InitialProgram.IP_FILESIZE))
			{
				array = new byte[discSectorStream.Length];
				discSectorStream.Read(array, 0, array.Length);
			}
			return InitialProgramConverter.ToInitialProgram(array, 0);
		}
		catch (Exception)
		{
		}
		finally
		{
			byte[] array = null;
		}
		return null;
	}

	private TrackFile FindNextImageFile(string fileName)
	{
		int startIndex = GetIndexFromFileName(fileName);
		if (startIndex == INVALID_FILE_INDEX)
		{
			return null;
		}
		string fileNamePrefixFromFileName = GetFileNamePrefixFromFileName(fileName);
		if (string.IsNullOrEmpty(fileNamePrefixFromFileName))
		{
			return null;
		}
		string[] files = Directory.GetFiles(Path.GetDirectoryName(fileName), fileNamePrefixFromFileName + "*" + Path.GetExtension(fileName));
		files = files.Where((string FilePath) => GetIndexFromFileName(FilePath) > startIndex).ToArray();
		if (files.Length > 0)
		{
			string fileName2 = files[0];
			return new TrackFile(GetIndexFromFileName(fileName2), fileName2);
		}
		return null;
	}

	private string GetFileNamePrefixFromFileName(string fileName)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
		Match match = FIND_NEXT_FILE.Match(fileNameWithoutExtension);
		if (match.Success)
		{
			return match.Groups["prefix"].Value;
		}
		return string.Empty;
	}

	private int GetIndexFromFileName(string fileName)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
		Match match = FIND_NEXT_FILE.Match(fileNameWithoutExtension);
		if (match.Success)
		{
			return int.Parse(match.Groups["index"].Value);
		}
		return INVALID_FILE_INDEX;
	}
}
