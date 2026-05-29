using System;

namespace SEGATools.Binary;

public class SEGALibraryVersion : IComparable<SEGALibraryVersion>
{
	public string Major { get; private set; }

	public string Minor { get; private set; }

	public SEGALibraryVersion(string major, string minor)
	{
		Major = major;
		Minor = minor;
	}

	public override bool Equals(object obj)
	{
		if (obj == null || (object)GetType() != obj.GetType())
		{
			return false;
		}
		SEGALibraryVersion other = (SEGALibraryVersion)obj;
		return CompareTo(other) == 0;
	}

	public override string ToString()
	{
		return $"{Major}.{Minor}";
	}

	public override int GetHashCode()
	{
		int num = 1;
		num += 17 * Major.GetHashCode();
		return num + 31 * Minor.GetHashCode();
	}

	public int CompareTo(SEGALibraryVersion other)
	{
		int num = Major.CompareTo(other.Major);
		if (num != 0)
		{
			return num;
		}
		return Minor.CompareTo(other.Minor);
	}
}
