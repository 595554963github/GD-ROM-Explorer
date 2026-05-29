using System;
using System.Text.RegularExpressions;
using SEGATools.Binary;

namespace SEGATools.Scanner;

public sealed class FileScannerPattern
{
	private static readonly string SEGA_IP_LIBRARIES = "^(?<library>\\w+)\\s(ver|version:)\\s(?<version_major>\\d+)(\\.)(?<version_minor>\\d+)(\\s|\\x00\\k<library>\\s)(build:)(?<date>\\w{3}\\s\\d{2}\\s\\d{4})\\s?(?<time>\\d{2}:\\d{2}:\\d{2})";

	public string CapturedString { get; private set; }

	public string Pattern { get; private set; }

	public Regex RegularExpression { get; private set; }

	public Match MatchResult { get; private set; }

	public Type ResultType { get; private set; }

	public static FileScannerPattern aPatternForSEGALibraries()
	{
		return new FileScannerPattern(SEGA_IP_LIBRARIES, IgnoreCase: true, typeof(SEGALibrary));
	}

	private FileScannerPattern(string Pattern, bool IgnoreCase, Type ResultType)
	{
		RegexOptions regexOptions = RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.CultureInvariant;
		if (IgnoreCase)
		{
			regexOptions |= RegexOptions.IgnoreCase;
		}
		this.Pattern = Pattern;
		RegularExpression = new Regex(Pattern, regexOptions);
		this.ResultType = ResultType;
	}

	public bool Match(string input)
	{
		MatchResult = RegularExpression.Match(input);
		CapturedString = MatchResult.Value.Replace('\0', ' ').Trim();
		return MatchResult.Success;
	}
}
