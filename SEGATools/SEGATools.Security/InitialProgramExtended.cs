using System.Collections.Generic;
using SEGATools.Binary;

namespace SEGATools.Security;

public class InitialProgramExtended : InitialProgram
{
	public List<SEGALibrary> Libraries;

	private InitialProgramExtended(InitialProgram ip, List<SEGALibrary> libraries)
	{
		base.AreaSymbols = ip.AreaSymbols;
		base.CompanyName = ip.CompanyName;
		base.ComputedCRC = ip.ComputedCRC;
		base.CRC = ip.CRC;
		base.CustomBrandingImage = ip.CustomBrandingImage;
		base.DeviceInformation = ip.DeviceInformation;
		base.HardwareID = ip.HardwareID;
		base.MainBinary = ip.MainBinary;
		base.MakerID = ip.MakerID;
		base.ProductID = ip.ProductID;
		base.ProductVersion = ip.ProductVersion;
		base.RawData = ip.RawData;
		base.RawPeripherals = ip.RawPeripherals;
		base.ReleaseDate = ip.ReleaseDate;
		base.SegaLicenseImage = ip.SegaLicenseImage;
		base.SegaTradeMarkImage = ip.SegaTradeMarkImage;
		base.SoftwareName = ip.SoftwareName;
		base.TableOfContent = ip.TableOfContent;
		Libraries = libraries;
	}

	public static InitialProgramExtended create(InitialProgram ip, List<SEGALibrary> libraries)
	{
		return new InitialProgramExtended(ip, libraries);
	}
}
