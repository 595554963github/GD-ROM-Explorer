using System;
using System.Collections.Generic;
using Microsoft.Win32;

namespace SEGATools.Registry;

public class ProgramAssociationInfo
{
	private RegistryWrapper registryWrapper = new RegistryWrapper();

	protected string progId;

	public bool AlwaysShowExtension
	{
		get
		{
			return GetAlwaysShowExt();
		}
		set
		{
			SetAlwaysShowExt(value);
		}
	}

	public string Description
	{
		get
		{
			return GetDescription();
		}
		set
		{
			SetDescription(value);
		}
	}

	public EditFlags EditFlags
	{
		get
		{
			return GetEditFlags();
		}
		set
		{
			SetEditFlags(value);
		}
	}

	public ProgramIcon DefaultIcon
	{
		get
		{
			return GetDefaultIcon();
		}
		set
		{
			SetDefaultIcon(value);
		}
	}

	public ProgramVerb[] Verbs
	{
		get
		{
			return GetVerbs();
		}
		set
		{
			SetVerbs(value);
		}
	}

	public string ProgID => progId;

	public bool Exists
	{
		get
		{
			RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
			try
			{
				if (progId == string.Empty)
				{
					return false;
				}
				RegistryKey registryKey = classesRoot.OpenSubKey(progId);
				if (registryKey == null)
				{
					return false;
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
				return false;
			}
			return true;
		}
	}

	public void Create()
	{
		if (!Exists)
		{
			RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
			classesRoot.CreateSubKey(progId);
		}
	}

	public ProgramAssociationInfo Create(ProgramVerb verb)
	{
		return Create(string.Empty, EditFlags.None, new ProgramVerb[1] { verb });
	}

	public ProgramAssociationInfo Create(ProgramVerb[] verbs)
	{
		return Create(string.Empty, EditFlags.None, verbs);
	}

	public ProgramAssociationInfo Create(string description, ProgramVerb verb)
	{
		return Create(description, EditFlags.None, new ProgramVerb[1] { verb });
	}

	public ProgramAssociationInfo Create(string description, ProgramVerb[] verbs)
	{
		return Create(description, EditFlags.None, verbs);
	}

	public ProgramAssociationInfo Create(string description, EditFlags editFlags, ProgramVerb verb)
	{
		return Create(description, editFlags, new ProgramVerb[1] { verb });
	}

	public ProgramAssociationInfo Create(string description, EditFlags editFlags, ProgramVerb[] verbs)
	{
		if (Exists)
		{
			Delete();
		}
		Create();
		if (description != string.Empty)
		{
			Description = description;
		}
		if (editFlags != 0)
		{
			EditFlags = editFlags;
		}
		Verbs = verbs;
		return this;
	}

	protected bool GetAlwaysShowExt()
	{
		if (!Exists)
		{
			throw new Exception("扩展不存在");
		}
		RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
		RegistryKey registryKey = classesRoot.OpenSubKey(progId);
		object value = registryKey.GetValue("AlwaysShowExt", "ThisValueShouldNotExist");
		if (value.ToString() == "ThisValueShouldNotExist")
		{
			return false;
		}
		return true;
	}

	protected void SetAlwaysShowExt(bool value)
	{
		if (!Exists)
		{
			throw new Exception("扩展不存在");
		}
		if (value)
		{
			registryWrapper.Write(progId, "AlwaysShowExt", string.Empty);
		}
		else
		{
			registryWrapper.Delete(progId, "AlwaysShowExt");
		}
		ShellNotification.NotifyOfChange();
	}

	protected string GetDescription()
	{
		if (!Exists)
		{
			throw new Exception("扩展不存在");
		}
		object obj = registryWrapper.Read(progId, string.Empty);
		if (obj == null)
		{
			return string.Empty;
		}
		return obj.ToString();
	}

	protected void SetDescription(string description)
	{
		if (!Exists)
		{
			throw new Exception("扩展不存在");
		}
		registryWrapper.Write(progId, string.Empty, description);
		ShellNotification.NotifyOfChange();
	}

	protected EditFlags GetEditFlags()
	{
		if (!Exists)
		{
			throw new Exception("扩展不存在");
		}
		object obj = registryWrapper.Read(progId, "EditFlags");
		if (obj == null)
		{
			return EditFlags.None;
		}
		if (obj is byte[])
		{
			if (!TryGetInt(obj as byte[], out var val))
			{
				return EditFlags.None;
			}
			obj = val;
		}
		try
		{
			return (EditFlags)Convert.ToUInt32(obj);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
		}
		return EditFlags.None;
	}

	protected void SetEditFlags(EditFlags flags)
	{
		if (!Exists)
		{
			throw new Exception("扩展不存在");
		}
		registryWrapper.Write(progId, "EditFlags", flags);
		ShellNotification.NotifyOfChange();
	}

	protected ProgramIcon GetDefaultIcon()
	{
		if (!Exists)
		{
			throw new Exception("扩展不存在");
		}
		object obj = registryWrapper.Read(progId + "\\DefaultIcon", "");
		if (obj == null)
		{
			return ProgramIcon.None;
		}
		return ProgramIcon.Parse(obj.ToString());
	}

	protected void SetDefaultIcon(ProgramIcon icon)
	{
		if (!Exists)
		{
			throw new Exception("扩展不存在");
		}
		if (icon != ProgramIcon.None)
		{
			registryWrapper.Write(progId + "\\DefaultIcon", "", icon.ToString());
			ShellNotification.NotifyOfChange();
		}
	}

	protected ProgramVerb[] GetVerbs()
	{
		if (!Exists)
		{
			throw new Exception("扩展不存在");
		}
		RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
		RegistryKey registryKey = classesRoot.OpenSubKey(progId);
		List<ProgramVerb> list = new List<ProgramVerb>();
		registryKey = registryKey.OpenSubKey("shell", writable: false);
		if (registryKey != null)
		{
			string[] subKeyNames = registryKey.GetSubKeyNames();
			string[] array = subKeyNames;
			foreach (string name in array)
			{
				RegistryKey registryKey2 = registryKey.OpenSubKey(name);
				if (registryKey2 != null)
				{
					registryKey2 = registryKey2.OpenSubKey("command");
					if (registryKey2 != null)
					{
						string command = (string)registryKey2.GetValue("", "", RegistryValueOptions.DoNotExpandEnvironmentNames);
						list.Add(new ProgramVerb(name, command));
					}
				}
			}
			registryKey.Close();
		}
		classesRoot.Close();
		return list.ToArray();
	}

	protected void SetVerbs(ProgramVerb[] verbs)
	{
		if (!Exists)
		{
			throw new Exception("扩展不存在");
		}
		RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
		RegistryKey registryKey = classesRoot.OpenSubKey(progId, writable: true);
		RegistryKey registryKey2 = registryKey.OpenSubKey("shell", writable: true);
		if (registryKey2 != null)
		{
			registryKey.DeleteSubKeyTree("shell");
		}
		registryKey2 = registryKey.CreateSubKey("shell");
		foreach (ProgramVerb programVerb in verbs)
		{
			RegistryKey registryKey3 = registryKey2.CreateSubKey(programVerb.Name.ToLower());
			RegistryKey registryKey4 = registryKey3.CreateSubKey("command");
			registryKey4.SetValue(string.Empty, programVerb.Command, RegistryValueKind.ExpandString);
			registryKey4.Close();
			registryKey3.Close();
		}
		ShellNotification.NotifyOfChange();
	}

	protected void AddVerbInternal(ProgramVerb verb)
	{
		RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
		RegistryKey registryKey = classesRoot.OpenSubKey(progId).OpenSubKey("shell", writable: true);
		if (registryKey == null)
		{
			registryKey = classesRoot.OpenSubKey(progId, writable: true).CreateSubKey("shell");
		}
		RegistryKey registryKey2 = registryKey.OpenSubKey(verb.Name, writable: true);
		if (registryKey2 == null)
		{
			registryKey2 = registryKey.CreateSubKey(verb.Name);
		}
		registryKey = registryKey2;
		registryKey2 = registryKey.OpenSubKey("command", writable: true);
		if (registryKey2 == null)
		{
			registryKey2 = registryKey.CreateSubKey("command");
		}
		registryKey2.SetValue(string.Empty, verb.Command, RegistryValueKind.ExpandString);
		registryKey2.Close();
		registryKey.Close();
		classesRoot.Close();
		ShellNotification.NotifyOfChange();
	}

	protected void RemoveVerbInternal(string name)
	{
		RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
		RegistryKey registryKey = classesRoot.OpenSubKey(progId);
		registryKey = registryKey.OpenSubKey("shell", writable: true);
		if (registryKey == null)
		{
			throw new RegistryException("未找到Shell密钥");
		}
		string[] subKeyNames = registryKey.GetSubKeyNames();
		string[] array = subKeyNames;
		foreach (string text in array)
		{
			if (text == name)
			{
				registryKey.DeleteSubKeyTree(name);
				break;
			}
		}
		registryKey.Close();
		classesRoot.Close();
		ShellNotification.NotifyOfChange();
	}

	public void Delete()
	{
		if (!Exists)
		{
			throw new Exception("未找到密钥");
		}
		RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
		classesRoot.DeleteSubKeyTree(progId);
	}

	public void AddVerb(ProgramVerb verb)
	{
		AddVerbInternal(verb);
	}

	public void RemoveVerb(ProgramVerb verb)
	{
		if (verb == null)
		{
			throw new NullReferenceException();
		}
		RemoveVerb(verb.Name);
	}

	public void RemoveVerb(string name)
	{
		RemoveVerbInternal(name);
	}

	public ProgramAssociationInfo(string progId)
	{
		this.progId = progId;
	}

	private bool TryGetInt(byte[] arr, out int val)
	{
		try
		{
			if (arr.Length == 0)
			{
				val = -1;
				return false;
			}
			if (arr.Length == 1)
			{
				val = arr[0];
			}
			else
			{
				val = BitConverter.ToInt32(arr, 0);
			}
			return true;
		}
		catch
		{
		}
		val = 0;
		return false;
	}
}
