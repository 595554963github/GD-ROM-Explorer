using System;
using System.Globalization;
using System.Text.RegularExpressions;
using SEGATools.Binary;

namespace SEGATools.Scanner;

public class FileScannerResultConverterForSEGALibrary : IFileScannerResultConverter<SEGALibrary>
{
	private static readonly Logger.ILog logger = Logger.CreateLog();

	public SEGALibrary ToResult(Match match)
	{
		try
		{
			string s = match.Groups["date"].Value + " " + match.Groups["time"].Value;
			DateTime buildOn = DateTime.ParseExact(s, "MMM dd yyyy HH:mm:ss", CultureInfo.CreateSpecificCulture("en-US").DateTimeFormat);
			SEGALibraryVersion version = new SEGALibraryVersion(match.Groups["version_major"].Value, match.Groups["version_minor"].Value);
			return new SEGALibrary(match.Groups["library"].Value, version, buildOn);
		}
		catch (Exception innerException)
		{
			throw FileScannerResultConverterException.aParsingException(innerException);
		}
	}
}
