using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using ImageReader.DiscFileSystem;
using ImageReader.ISO9660.DirectoryRecords;
using ImageReader.ImageReader;
using ImageReader.Stream;
using SEGATools.Encrypt;
using SEGATools.Security;

namespace SEGATools.DiscFileSystem;

public sealed class DiscFileSystemBuilder
{
	private static readonly Logger.ILog logger = Logger.CreateLog();

	private static readonly string NAOMI_GD_BINARY_NAME = "NAOMIGD.BIN";

	private static readonly Regex NAOMI_PRODUCT_ID_PREFIX = new Regex("GD.+-.*", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	private static readonly string NAOMI_KEY_FILE_EXT = "key";

	private static readonly string NAOMI_KEY_FILE_NAME = "key.txt";

	private static InitialProgram GetBootStrapFrom(IDiscTrack track)
	{
		byte[] array;
		using (DiscSectorStream discSectorStream = new DiscSectorStream(track.FileInputStream, track.TrackSector, 0u, InitialProgram.IP_FILESIZE, autoReleaseSource: true))
		{
			array = new byte[discSectorStream.Length];
			discSectorStream.Read(array, 0, array.Length);
		}
		try
		{
			return InitialProgramConverter.ToInitialProgram(array, 0);
		}
		catch (InitialProgramInvalidHardwareIdException)
		{
			return null;
		}
		finally
		{
			array = null;
		}
	}

	private static InitialProgram GetBootStrapFrom(IDiscSession session)
	{
		InitialProgram initialProgram = null;
		foreach (IDiscTrack dataTrack in session.DataTracks)
		{
			initialProgram = GetBootStrapFrom(dataTrack);
			if (initialProgram != null)
			{
				return initialProgram;
			}
		}
		return null;
	}

	private static DirectoryRecord GetMainBinary(IDiscFileSystem discFileSystem, DirectoryRecord rootDirectoryRecord, InitialProgram ip)
	{
		if (rootDirectoryRecord.Contains(NAOMI_GD_BINARY_NAME))
		{
			DirectoryRecord directoryRecord2 = rootDirectoryRecord.SubDirectories.Find((DirectoryRecord directoryRecord) => directoryRecord.ExtentSize.Equals(256u));
			DiscSectorStream discStreamForDirectoryRecord = discFileSystem.GetDiscStreamForDirectoryRecord(directoryRecord2);
			discStreamForDirectoryRecord.Seek(192L, SeekOrigin.Begin);
			byte[] array = new byte[64];
			discStreamForDirectoryRecord.Read(array, 0, array.Length);
			int i;
			for (i = 0; i < array.Length && array[i] != 0; i++)
			{
			}
			string NaomiMainBinaryFileName = Encoding.Default.GetString(array, 0, i);
			return rootDirectoryRecord.SubDirectories.Find((DirectoryRecord directoryRecord) => directoryRecord.Name.Equals(NaomiMainBinaryFileName));
		}
		string MainBinaryFileName = ip.MainBinary.Trim();
		if (rootDirectoryRecord.Contains(MainBinaryFileName))
		{
			return rootDirectoryRecord.SubDirectories.Find((DirectoryRecord directoryRecord) => directoryRecord.Name.Equals(MainBinaryFileName));
		}
		return null;
	}

	private static DESKey TryGetDESKey(string FileName)
	{
		string[] array = new string[2]
		{
			Path.ChangeExtension(FileName, NAOMI_KEY_FILE_EXT),
			Path.Combine(Path.GetDirectoryName(FileName), NAOMI_KEY_FILE_NAME)
		};
		foreach (string text in array)
		{
			logger.DebugFormat("在{0}中搜索DES密钥", text);
			if (!File.Exists(text))
			{
				continue;
			}
			using StreamReader streamReader = new StreamReader(text);
			string key = streamReader.ReadLine();
			if (DESKey.TryParse(key))
			{
				DESKey dESKey = DESKey.Parse(key);
				logger.DebugFormat("DES密钥在{0}中找到: {1}", text, dESKey);
				return dESKey;
			}
			logger.WarnFormat("无法解析{0}中的DES密钥", text);
		}
		logger.Debug("未找到DES密钥");
		return null;
	}

	public static IDiscFileSystem ToDisc(string FileName, IDiscFileSystemConverter DiscFileSystemConverter, bool computePathTable)
	{
		IDiscFileSystem discFileSystem = DiscFileSystemConverter.ToDiscFileSystem(FileName);
		foreach (IDiscSession item in discFileSystem.Sessions.FindAll((IDiscSession s) => s.DataTracks.Count > 0))
		{
			if (item.DataTracks.Count >= 1)
			{
				IDiscTrack discTrack = item.DataTracks[0];
				try
				{
					using DiscImageReader discImageReader = new DiscImageReader();
					discImageReader.ParsePathTable = !computePathTable;
					discImageReader.Open(discTrack.FileInputStream, discTrack.LogicalBlockAddress, discTrack.TrackSector);
					item.PrimaryVolumeDescriptor = discImageReader.PrimaryVolumeDescriptor;
					item.RootDirectoryRecord = discImageReader.PrimaryVolumeDescriptor.RootDirectoryRecord;
				}
				catch (DiscImageReaderException)
				{
				}
			}
			item.BootStrap = GetBootStrapFrom(item);
		}
		IDiscSession discSession = discFileSystem.Sessions.LastOrDefault((IDiscSession session) => session.RootDirectoryRecord != null);
		if (discSession == null)
		{
			throw DiscFileSystemException.noFileSystemFoundException();
		}
		IDiscSession discSession2 = discFileSystem.Sessions.LastOrDefault((IDiscSession s) => s.BootStrap != null);
		if (discSession2 != null && discSession2.BootStrap != null)
		{
			discFileSystem.DiscType = DiscImageType.Dreamcast;
			InitialProgram bootStrap = discSession2.BootStrap;
			discSession.MainBinary = GetMainBinary(discFileSystem, discSession.RootDirectoryRecord, bootStrap);
			if (NAOMI_PRODUCT_ID_PREFIX.Match(bootStrap.ProductID).Success)
			{
				discFileSystem.DiscType = DiscImageType.Naomi;
				discFileSystem.NaomiDESKey = TryGetDESKey(FileName);
			}
			discFileSystem.DiscName = bootStrap.SoftwareName.Trim();
			discFileSystem.MainBinary = discSession.MainBinary;
		}
		return discFileSystem;
	}
}
