using System;
using System.Globalization;
using System.Text;
using SEGATools.Graphics;

namespace SEGATools.Security;

public class InitialProgramConverter
{
	public static readonly int INITIAL_PROGRAM_SIZE = 32768;

	private static readonly Logger.ILog logger = Logger.CreateLog();

	private static readonly string HARDWARE_ID = "SEGA SEGAKATANA";

	private static readonly string MAKER_ID = "SEGA ENTERPRISES";

	private static readonly int OFFSET_HARDWARE_ID = 0;

	private static readonly int OFFSET_MAKER_ID = 16;

	private static readonly int OFFSET_CRC = 32;

	private static readonly int OFFSET_DEVICE_INFORMATION = 37;

	private static readonly int OFFSET_AREA_SYMBOLS = 48;

	private static readonly int OFFSET_PERIPHERALS = 56;

	private static readonly int OFFSET_PRODUCT_ID = 64;

	private static readonly int OFFSET_PRODUCT_VERSION = 74;

	private static readonly int OFFSET_RELEASE_DATE = 80;

	private static readonly int OFFSET_MAIN_BINARY = 96;

	private static readonly int OFFSET_COMPAGNY_NAME = 112;

	private static readonly int OFFSET_SOFWARE_NAME = 128;

	private static readonly int OFFSET_TOC = 256;

	private static readonly int OFFSET_SEGA_LICENSE_LOGO = 9111;

	private static readonly int OFFSET_SEGA_TRADEMARK_LOGO = 8812;

	private static readonly int OFFSET_SEGA_CUSTOM_BRANDING_LOGO = 14368;

	public static InitialProgram ToInitialProgram(byte[] buffer, int startIndex)
	{
		if (startIndex < 0 || buffer.Length - startIndex < INITIAL_PROGRAM_SIZE)
		{
			throw new ArgumentOutOfRangeException();
		}
		InitialProgram initialProgram = new InitialProgram();
		initialProgram.HardwareID = ParseField("hardware ID", buffer, startIndex + OFFSET_HARDWARE_ID, 15);
		if (!initialProgram.HardwareID.Equals(HARDWARE_ID))
		{
			throw new InitialProgramInvalidHardwareIdException();
		}
		initialProgram.MakerID = ParseField("maker ID", buffer, startIndex + OFFSET_MAKER_ID, 16);
		if (!initialProgram.MakerID.Equals(MAKER_ID))
		{
			throw new InitialProgramInvalidMakerIdException();
		}
		initialProgram.DeviceInformation = ParseField("device information", buffer, startIndex + OFFSET_DEVICE_INFORMATION, 11);
		initialProgram.AreaSymbols = ParseField("area symbols", buffer, startIndex + OFFSET_AREA_SYMBOLS, 7);
		initialProgram.RawPeripherals = ParseField("area symbols", buffer, startIndex + OFFSET_PERIPHERALS, 7);
		initialProgram.ProductID = ParseField("product ID", buffer, startIndex + OFFSET_PRODUCT_ID, 10);
		initialProgram.ProductVersion = ParseField("product version", buffer, startIndex + OFFSET_PRODUCT_VERSION, 6);
		initialProgram.CRC = ParseField("CRC", buffer, startIndex + OFFSET_CRC, 4);
		initialProgram.ComputedCRC = InitialProgramUtils.ComputeCRC(initialProgram.ProductID, initialProgram.ProductVersion).ToString("X4");
		string text = ParseField("release date", buffer, startIndex + OFFSET_RELEASE_DATE, 8);
		try
		{
			initialProgram.ReleaseDate = DateTime.ParseExact(text, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None);
		}
		catch (Exception innerException)
		{
			throw new InitialProgramReleaseDateParsingException(text, innerException);
		}
		initialProgram.MainBinary = ParseField("main binary", buffer, startIndex + OFFSET_MAIN_BINARY, 16);
		initialProgram.CompanyName = ParseField("company name", buffer, startIndex + OFFSET_COMPAGNY_NAME, 16);
		initialProgram.SoftwareName = ParseField("software name", buffer, startIndex + OFFSET_SOFWARE_NAME, 128);
		try
		{
			initialProgram.TableOfContent = InitialProgramTocConverter.ToInitialProgramToc(buffer, startIndex + OFFSET_TOC);
		}
		catch (InitialProgramTocException)
		{
		}
		byte[] array = new byte[INITIAL_PROGRAM_SIZE];
		Buffer.BlockCopy(buffer, startIndex, array, 0, INITIAL_PROGRAM_SIZE);
		initialProgram.RawData = array;
		initialProgram.SegaLicenseImage = GetMRImage(buffer, startIndex + OFFSET_SEGA_LICENSE_LOGO);
		initialProgram.SegaTradeMarkImage = GetMRImage(buffer, startIndex + OFFSET_SEGA_TRADEMARK_LOGO);
		initialProgram.CustomBrandingImage = GetMRImage(buffer, startIndex + OFFSET_SEGA_CUSTOM_BRANDING_LOGO);
		return initialProgram;
	}

	private static string ParseField(string fieldName, byte[] buffer, int startIndex, int lenght)
	{
		try
		{
			return Encoding.Default.GetString(buffer, startIndex, lenght);
		}
		catch (Exception innerException)
		{
			throw new InitialProgramFieldParsingException(fieldName, startIndex, innerException);
		}
	}

	private static MRImage GetMRImage(byte[] buffer, int startIndex)
	{
		try
		{
			return MRImageConverter.ToMRImage(buffer, startIndex);
		}
		catch (MRImageIdentifierMissingException)
		{
			return null;
		}
		catch (MRImageDecompressionException ex2)
		{
			logger.ErrorFormat("无法解压MR图像:{0}", ex2);
			throw new InitialProgramInvalidMRImageException(startIndex, ex2);
		}
	}
}
