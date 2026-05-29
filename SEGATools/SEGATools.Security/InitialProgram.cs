using System;
using System.IO;
using SEGATools.Graphics;

namespace SEGATools.Security;

public class InitialProgram
{
	public static readonly uint IP_FILESIZE = 32768u;

	private static readonly string IP_FILENAME = "IP.BIN";

	private static readonly string IP0000_FILENAME = "IP0000.BIN";

	public byte[] RawData { get; internal set; }

	public string RawPeripherals { get; internal set; }

	public string HardwareID { get; internal set; }

	public string MakerID { get; internal set; }

	public string CRC { get; internal set; }

	public string ComputedCRC { get; internal set; }

	public bool IsCRCValid => CRC.Equals(ComputedCRC);

	public string DeviceInformation { get; internal set; }

	public string AreaSymbols { get; internal set; }

	public string ProductID { get; internal set; }

	public string ProductVersion { get; internal set; }

	public string MainBinary { get; internal set; }

	public string CompanyName { get; internal set; }

	public string SoftwareName { get; internal set; }

	public DateTime ReleaseDate { get; internal set; }

	public InitialProgramToc TableOfContent { get; internal set; }

	public MRImage SegaLicenseImage { get; internal set; }

	public MRImage SegaTradeMarkImage { get; internal set; }

	public MRImage CustomBrandingImage { get; internal set; }

	public bool SupportVga
	{
		get
		{
			byte b = InitialProgramUtils.ConvertHexStringToBytes(RawPeripherals.Substring(5, 1))[0];
			return b == 1;
		}
	}

	public bool UseWindowsCE
	{
		get
		{
			byte b = InitialProgramUtils.ConvertHexStringToBytes(RawPeripherals.Substring(6, 1))[0];
			return b == 1;
		}
	}

	public bool SupportJapanArea => SupportArea(SupportedAreas.Japan);

	public bool SupportUsaArea => SupportArea(SupportedAreas.Usa);

	public bool SupportEuropeArea => SupportArea(SupportedAreas.Europe);

	public bool SupportGun => SupportPeripheral(SupportedPeripherals.Gun);

	public bool SupportKeyboard => SupportPeripheral(SupportedPeripherals.Keyboard);

	public bool SupportMouse => SupportPeripheral(SupportedPeripherals.Mouse);

	public bool SupportMemoryCard => SupportExpandedPeripheral(SupportedExpandedPeripherals.MemoryCard);

	public bool SupportSoundInputPeripheral => SupportExpandedPeripheral(SupportedExpandedPeripherals.SoundInputPeripheral);

	public bool SupportVibrator => SupportExpandedPeripheral(SupportedExpandedPeripherals.Vibrator);

	public bool SupportOtherDevices => SupportExpandedPeripheral(SupportedExpandedPeripherals.OtherDevices);

	public bool SupportStartABDirections => SupportButtons(SupportedButtons.StartABDirections);

	public bool SupportCButton => SupportButtons(SupportedButtons.CButton);

	public bool SupportDButton => SupportButtons(SupportedButtons.DButton);

	public bool SupportXButton => SupportButtons(SupportedButtons.XButton);

	public bool SupportYButton => SupportButtons(SupportedButtons.YButton);

	public bool SupportZButton => SupportButtons(SupportedButtons.ZButton);

	public bool SupportExpandedDirectionButtons => SupportButtons(SupportedButtons.ExpandedDirectionButtons);

	public bool SupportAnalogRTrigger => SupportButtons(SupportedButtons.AnalogRTrigger);

	public bool SupportAnalogLTrigger => SupportButtons(SupportedButtons.AnalogLTrigger);

	public bool SupportAnalogHorizontalController => SupportButtons(SupportedButtons.AnalogHorizontalController);

	public bool SupportAnalogVerticalController => SupportButtons(SupportedButtons.AnalogVerticalController);

	public bool SupportExpandedAnalogHorizontal => SupportButtons(SupportedButtons.ExpandedAnalogHorizontal);

	public bool SupportExpandedAnalogVertical => SupportButtons(SupportedButtons.ExpandedAnalogVertical);

	public System.IO.Stream Stream => new MemoryStream(RawData, 0, RawData.Length, writable: false);

	public string FileName
	{
		get
		{
			if (SegaLicenseImage != null)
			{
				return IP_FILENAME;
			}
			return IP0000_FILENAME;
		}
	}

	public bool SupportArea(SupportedAreas supportedAreas)
	{
		SupportedAreas supportedAreas2 = SupportedAreas.None;
		if (AreaSymbols[0] == 'J')
		{
			supportedAreas2 |= SupportedAreas.Japan;
		}
		if (AreaSymbols[1] == 'U')
		{
			supportedAreas2 |= SupportedAreas.Usa;
		}
		if (AreaSymbols[2] == 'E')
		{
			supportedAreas2 |= SupportedAreas.Europe;
		}
		return (supportedAreas2 & supportedAreas) == supportedAreas;
	}

	public bool SupportPeripheral(SupportedPeripherals supportedPeripherals)
	{
		SupportedPeripherals supportedPeripherals2 = (SupportedPeripherals)InitialProgramUtils.ConvertHexStringToBytes(RawPeripherals.Substring(0, 1))[0];
		return (supportedPeripherals2 & supportedPeripherals) == supportedPeripherals;
	}

	public bool SupportExpandedPeripheral(SupportedExpandedPeripherals supportedExpandedPeripherals)
	{
		SupportedExpandedPeripherals supportedExpandedPeripherals2 = (SupportedExpandedPeripherals)InitialProgramUtils.ConvertHexStringToBytes(RawPeripherals.Substring(4, 1))[0];
		return (supportedExpandedPeripherals2 & supportedExpandedPeripherals) == supportedExpandedPeripherals;
	}

	public bool SupportButtons(SupportedButtons supportedButtons)
	{
		byte[] value = InitialProgramUtils.ConvertHexStringToBytes(RawPeripherals.Substring(0, 4));
		SupportedButtons supportedButtons2 = (SupportedButtons)BitConverter.ToUInt32(value, 0);
		return (supportedButtons2 & supportedButtons) == supportedButtons;
	}
}
