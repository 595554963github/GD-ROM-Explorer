using System;

namespace SEGATools.Binary;

public class SEGALibrary
{
	public static readonly SEGALibrary AIP_103 = new SEGALibrary("AIP", new SEGALibraryVersion("1", "03"));

	public static readonly SEGALibrary AIPf_105 = new SEGALibrary("AIPf", new SEGALibraryVersion("1", "05"));

	public static readonly SEGALibrary SYTMR_053 = new SEGALibrary("syTmr", new SEGALibraryVersion("0", "53"));

	public static readonly SEGALibrary FMMNG_103 = new SEGALibrary("fmMng", new SEGALibraryVersion("1", "03"));

	public string Name { get; private set; }

	public SEGALibraryVersion Version { get; private set; }

	public DateTime BuildDate { get; private set; }

	public SEGALibraryType GetLibraryType()
	{
		return GetTypeFromName(Name);
	}

	public SEGALibrary(string Name, SEGALibraryVersion Version)
		: this(Name, Version, default(DateTime))
	{
	}

	public SEGALibrary(string Name, SEGALibraryVersion Version, DateTime BuildOn)
	{
		this.Name = Name;
		this.Version = Version;
		BuildDate = BuildOn;
	}

	public override string ToString()
	{
		return $"[{Name} v{Version} build: {BuildDate}]";
	}

	public override bool Equals(object obj)
	{
		if (obj == null || (object)GetType() != obj.GetType())
		{
			return false;
		}
		SEGALibrary sEGALibrary = (SEGALibrary)obj;
		if (GetLibraryType() != sEGALibrary.GetLibraryType())
		{
			return false;
		}
		if (!Version.Equals(sEGALibrary.Version))
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		int num = 1;
		num += 17 * Name.GetHashCode();
		return num + 31 * Version.GetHashCode();
	}

	private static SEGALibraryType GetTypeFromName(string Name)
	{
		if (AIP_103.Name.Equals(Name, StringComparison.InvariantCultureIgnoreCase))
		{
			return SEGALibraryType.AIP;
		}
		if (AIPf_105.Name.Equals(Name, StringComparison.InvariantCultureIgnoreCase))
		{
			return SEGALibraryType.AIP;
		}
		if (SYTMR_053.Name.Equals(Name, StringComparison.InvariantCultureIgnoreCase))
		{
			return SEGALibraryType.SYS_TIMER;
		}
		if (FMMNG_103.Name.Equals(Name, StringComparison.InvariantCultureIgnoreCase))
		{
			return SEGALibraryType.FLASH_MEMORY_MANAGER;
		}
		return SEGALibraryType.UNKNOWN;
	}
}
