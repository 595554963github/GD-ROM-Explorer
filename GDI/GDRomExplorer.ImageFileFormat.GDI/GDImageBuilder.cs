using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using ImageReader.DiscSectors;
using SEGATools.DiscFileSystem;

namespace GDRomExplorer.ImageFileFormat.GDI;

public class GDImageBuilder : IDiscFileSystemConverter
{
	private static readonly Regex gdiRegex = new Regex("^(?<index>[1-9]|[1-9][0-9]?)[ \\t]+(?<lba>[0-9]{1,6}?)[ \\t]+(?<type>0|4?)[ \\t]+(?<mode>2352|2048?)[ \\t]+(?<filename>\".+\\.\\S{1,4}\"|\\S+\\.\\S{1,4}?)[ \\t]+(?<offset>[+-]*[0-9]{1,6}?)[ \\t]*$", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly string FIRST_SESSION_NAME = "Single Density";

	private static readonly string SECOND_SESSION_NAME = "High Density";

	private static readonly int HIGH_DENSITY_START_LBA = 45000;

	private static readonly bool SUPPORT_DATA_EXTRACTION = true;

	private static readonly bool SUPPORT_CUE_EXPORT = true;

	private static readonly bool SUPPORT_GDI_EXPORT = true;

	protected IGDIFileSystemValidator Validator;

	protected IInitialProgramProvider IpProvider;

	public GDImageBuilder()
	{
		IpProvider = new InitialProgramProvider();
		Validator = new GDIFileSystemValidator(IpProvider);
	}

	public IDiscFileSystem ToDiscFileSystem(string imageFileName)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Expected O, but got Unknown
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Expected O, but got Unknown
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Invalid comparison between Unknown and I4
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected O, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected O, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Expected O, but got Unknown
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		short result = 0;
		short num = 0;
		List<IDiscTrack> list = new List<IDiscTrack>();
		List<IDiscTrack> list2 = new List<IDiscTrack>();
		short num2 = 1;
		using (StreamReader streamReader = new StreamReader(imageFileName))
		{
			string s = streamReader.ReadLine().Trim();
			if (!short.TryParse(s, out result))
			{
				throw new DiscFormatException($"Wrong track index at line {num2}");
			}
			num2++;
			if (result > 99)
			{
				throw new DiscFormatException($"Too many tracks: maximum is 99, got {result}");
			}
			while (!streamReader.EndOfStream)
			{
				string text = streamReader.ReadLine().Trim();
				if (string.IsNullOrEmpty(text))
				{
					num2++;
					continue;
				}
				Match match = gdiRegex.Match(text);
				if (!match.Success)
				{
					throw new DiscFormatException($"Unable to parse track at line {num2}");
				}
				TrackModeType val;
				if (match.Groups["type"].Value == "4")
				{
					val = (TrackModeType)4;
				}
				else
				{
					if (!(match.Groups["type"].Value == "0"))
					{
						throw new DiscFormatException(string.Format("Wrong track type: got {0} whereas 0 for audio or 4 for data was expected", match.Groups["type"].Value));
					}
					val = (TrackModeType)0;
				}
				IDiscSector val2;
				if (match.Groups["mode"].Value == "2352")
				{
					val2 = (IDiscSector)(((int)val != 4) ? ((object)new RawSector()) : ((object)new CDROMMode1RawSector()));
				}
				else
				{
					if (!(match.Groups["mode"].Value == "2048"))
					{
						throw new DiscFormatException(string.Format("Wrong track mode: got {0} whereas 2352 or 2048 was expected", match.Groups["mode"].Value));
					}
					val2 = (IDiscSector)new ISO9660Sector();
				}
				if (!int.TryParse(match.Groups["index"].Value, out var result2))
				{
					throw new DiscFormatException(string.Format("Wrong track index: {0}", match.Groups["index"].Value));
				}
				if (!uint.TryParse(match.Groups["lba"].Value, out var result3))
				{
					throw new DiscFormatException(string.Format("Wrong logical block address: {0}", match.Groups["lba"].Value));
				}
				if (!int.TryParse(match.Groups["offset"].Value, out var result4))
				{
					throw new DiscFormatException(string.Format("Wrong offset: {0}", match.Groups["offset"].Value));
				}
				string text2 = match.Groups["filename"].Value.Trim();
				text2 = text2.Replace("\"", "");
				if (!Path.IsPathRooted(text2))
				{
					text2 = Path.Combine(Path.GetDirectoryName(imageFileName), text2);
				}
				if (!File.Exists(text2))
				{
					throw new DiscFormatException($"File missing: {text2}");
				}
				FileInfo fileInfo = new FileInfo(text2);
				IDiscTrack val3 = (IDiscTrack)new DiscTrack(text2, (long)result4, fileInfo.Length, result3, result2, val, val2);
				Validator.CheckDiscTrackSize(val3);
				if (val3.LogicalBlockAddress < HIGH_DENSITY_START_LBA)
				{
					list.Add(val3);
				}
				else
				{
					list2.Add(val3);
				}
				num++;
				num2++;
			}
			if (result != num)
			{
				throw new DiscFormatException($"Number of tracks doesn't match: expected {result}, got {num}");
			}
		}
		List<IDiscSession> list3 = new List<IDiscSession>();
		list3.Add((IDiscSession)new DiscSession(1, FIRST_SESSION_NAME, list));
		list3.Add((IDiscSession)new DiscSession(2, SECOND_SESSION_NAME, list2));
		List<IDiscSession> list4 = list3;
		DiscFileSystem val4 = new DiscFileSystem(imageFileName, list4, SUPPORT_DATA_EXTRACTION, SUPPORT_CUE_EXPORT, SUPPORT_GDI_EXPORT);
		Validator.CheckDiscFileSystem((IDiscFileSystem)(object)val4);
		return (IDiscFileSystem)(object)val4;
	}
}
