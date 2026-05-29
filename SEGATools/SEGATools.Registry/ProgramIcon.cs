namespace SEGATools.Registry;

public class ProgramIcon
{
	public static readonly ProgramIcon None = new ProgramIcon();

	private string path;

	private int index;

	public int Index
	{
		get
		{
			return index;
		}
		set
		{
			index = value;
		}
	}

	public string Path
	{
		get
		{
			return path;
		}
		set
		{
			path = value;
		}
	}

	public ProgramIcon(string path, int index)
	{
		this.path = path;
		this.index = index;
	}

	public ProgramIcon(string path)
	{
		this.path = path;
		index = 0;
	}

	public ProgramIcon()
	{
		path = string.Empty;
		index = 0;
	}

	public override string ToString()
	{
		return path + "," + index;
	}

	public static ProgramIcon Parse(string regString)
	{
		if (regString == string.Empty)
		{
			return new ProgramIcon("");
		}
		if (regString.StartsWith("\"") && regString.EndsWith("\"") && regString.Length > 3)
		{
			regString = regString.Substring(1, regString.Length - 2);
		}
		int num = 0;
		int num2 = regString.IndexOf(",");
		if (num2 == -1)
		{
			num2 = regString.Length;
		}
		else
		{
			num = int.Parse(regString.Substring(num2 + 1));
		}
		string text = regString.Substring(0, num2);
		return new ProgramIcon(text, num);
	}

	public static bool operator ==(ProgramIcon lv, ProgramIcon rv)
	{
		if (object.ReferenceEquals(lv, null) && object.ReferenceEquals(rv, null))
		{
			return true;
		}
		if (object.ReferenceEquals(lv, null) || object.ReferenceEquals(rv, null))
		{
			return false;
		}
		if (lv.path == rv.path && lv.index == rv.index)
		{
			return true;
		}
		return false;
	}

	public static bool operator !=(ProgramIcon lv, ProgramIcon rv)
	{
		return !(lv == rv);
	}

	public override bool Equals(object obj)
	{
		return this == obj as ProgramIcon;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
