using System;
using System.Runtime.InteropServices;
using System.Text;

namespace SEGATools.Security;

internal sealed class InitialProgramTocConverter
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 388)]
	private struct TOC
	{
		[FieldOffset(0)]
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 97, ArraySubType = UnmanagedType.U4)]
		public uint[] Tracks;

		[FieldOffset(388)]
		public uint FirstTrack;

		[FieldOffset(392)]
		public uint LastTrack;

		[FieldOffset(396)]
		public uint LeadOut;
	}

	private const string TOC_ID = "TOC1";

	private const int TOC_ID_LENGTH = 4;

	private const int TOC_TRACKINFO_LENGTH = 4;

	private const int TOC_NUMBER_OF_TRACKINFO = 97;

	private const int TOC_TRACKINFO_SIZE = 388;

	private const int TOC_DATA_SIZE = 392;

	private const int TOC_TRACK_INDEX_OFFSET = 3;

	private const int TOC_TRACK_POST_GAP = 150;

	private static readonly Logger.ILog logger = Logger.CreateLog();

	private static uint TocTrackNumber(uint n)
	{
		return (n & 0xFF0000) >> 16;
	}

	private static uint TocTrackFAD(uint n)
	{
		return n & 0xFFFFFFu;
	}

	private static InitialProgramTrackInfo.ControlData TocTrackType(uint n)
	{
		return (InitialProgramTrackInfo.ControlData)((n & 0xF0000000u) >> 28);
	}

	internal static InitialProgramToc ToInitialProgramToc(byte[] buffer, int startIndex)
	{
		if (startIndex < 0 || buffer.Length - startIndex < 392)
		{
			logger.ErrorFormat("缓冲区太小:{0}字节", buffer.Length - startIndex);
			throw new ArgumentOutOfRangeException();
		}
		string @string = Encoding.ASCII.GetString(buffer, startIndex, "TOC1".Length);
		if (!"TOC1".Equals(@string))
		{
			logger.ErrorFormat("预期TOC标识符\"{0}\", got \"{1}\"", "TOC1", @string);
			throw new InitialProgramTocIdentifierMissingException();
		}
		IntPtr ptr = Marshal.UnsafeAddrOfPinnedArrayElement((Array)buffer, startIndex + 4);
		TOC tOC = (TOC)Marshal.PtrToStructure(ptr, typeof(TOC));
		int num = (int)(TocTrackNumber(tOC.LastTrack) - TocTrackNumber(tOC.FirstTrack) + 1);
		logger.InfoFormat("轨道数 = {0}", num);
		if (num <= 0)
		{
			throw new InitialProgramTocWrongNumberOfTracksException();
		}
		InitialProgramTrackInfo[] array = new InitialProgramTrackInfo[num];
		int num2 = array.Length - 1;
		for (int num3 = num2; num3 >= 0; num3--)
		{
			uint n = tOC.Tracks[num3];
			uint startFAD = TocTrackFAD(n);
			InitialProgramTrackInfo.ControlData controlData = TocTrackType(n);
			if (!Enum.IsDefined(typeof(InitialProgramTrackInfo.ControlData), controlData))
			{
				logger.ErrorFormat("不支持跟踪{0}控制值:{1}", num3, controlData);
				throw new InitialProgramTocWrongControlDataException(num3, controlData);
			}
			InitialProgramTocTrackBuilder initialProgramTocTrackBuilder = InitialProgramTocTrackBuilder.aTrackWithIndex(3 + num3).WithStartFAD(startFAD).WithCtrl(controlData);
			uint num4;
			if (num3 == num2)
			{
				num4 = TocTrackFAD(tOC.LeadOut) - 1;
			}
			else
			{
				uint n2 = tOC.Tracks[num3 + 1];
				num4 = TocTrackFAD(n2) - 1;
				if (controlData != TocTrackType(n2))
				{
					num4 -= 150;
				}
			}
			initialProgramTocTrackBuilder.WithLastFAD(num4);
			InitialProgramTrackInfo arg = (array[num3] = initialProgramTocTrackBuilder.Build());
			logger.DebugFormat("IP TOC: found {0}", arg);
		}
		return new InitialProgramToc(array);
	}
}
