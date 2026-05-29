using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using Microsoft.Win32;

namespace SEGATools.Registry;

public class FileAssociationInfo
{
	private RegistryWrapper registryWrapper = new RegistryWrapper();

	private string extension;

	public string ContentType
	{
		get
		{
			return GetContentType(this);
		}
		set
		{
			SetContentType(this, value);
		}
	}

	public bool Exists
	{
		get
		{
			RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
			try
			{
				RegistryKey registryKey = classesRoot.OpenSubKey(extension);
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

	public string Extension
	{
		get
		{
			return extension;
		}
		set
		{
			extension = value;
		}
	}

	public string[] OpenWithList
	{
		get
		{
			return GetOpenWithList(this);
		}
		set
		{
			SetOpenWithList(this, value);
		}
	}

	public PerceivedTypes PerceivedType
	{
		get
		{
			return GetPerceivedType(this);
		}
		set
		{
			SetPerceivedType(this, value);
		}
	}

	public Guid PersistentHandler
	{
		get
		{
			return GetPersistentHandler(this);
		}
		set
		{
			SetPersistentHandler(this, value);
		}
	}

	[XmlAttribute]
	public string ProgID
	{
		get
		{
			return GetProgID(this);
		}
		set
		{
			SetProgID(this, value);
		}
	}

	public static string[] GetExtensions()
	{
		RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
		List<string> list = new List<string>();
		string[] subKeyNames = classesRoot.GetSubKeyNames();
		string[] array = subKeyNames;
		foreach (string text in array)
		{
			if (text.StartsWith("."))
			{
				list.Add(text);
			}
		}
		return list.ToArray();
	}

	public void Create()
	{
		Create(this);
	}

	public void Delete()
	{
		Delete(this);
	}

	public bool IsValid(string extension, string progId)
	{
		FileAssociationInfo fileAssociationInfo = new FileAssociationInfo(extension);
		if (!fileAssociationInfo.Exists)
		{
			return false;
		}
		if (progId != fileAssociationInfo.ProgID)
		{
			return false;
		}
		return true;
	}

	public FileAssociationInfo(string extension)
	{
		this.extension = extension;
	}

	public FileAssociationInfo Create(string progId)
	{
		return Create(progId, PerceivedTypes.None, string.Empty, null);
	}

	public FileAssociationInfo Create(string progId, PerceivedTypes perceivedType)
	{
		return Create(progId, perceivedType, string.Empty, null);
	}

	public FileAssociationInfo Create(string progId, PerceivedTypes perceivedType, string contentType)
	{
		return Create(progId, PerceivedTypes.None, contentType, null);
	}

	public FileAssociationInfo Create(string progId, PerceivedTypes perceivedType, string contentType, string[] openwithList)
	{
		FileAssociationInfo fileAssociationInfo = new FileAssociationInfo(extension);
		if (fileAssociationInfo.Exists)
		{
			fileAssociationInfo.Delete();
		}
		fileAssociationInfo.Create();
		fileAssociationInfo.ProgID = progId;
		if (perceivedType != 0)
		{
			fileAssociationInfo.PerceivedType = perceivedType;
		}
		if (contentType != string.Empty)
		{
			fileAssociationInfo.ContentType = contentType;
		}
		if (openwithList != null)
		{
			fileAssociationInfo.OpenWithList = openwithList;
		}
		return fileAssociationInfo;
	}

	protected string[] GetOpenWithList(FileAssociationInfo file)
	{
		if (!file.Exists)
		{
			throw new Exception("扩展不存在");
		}
		RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
		RegistryKey registryKey = classesRoot.OpenSubKey(file.extension);
		registryKey = registryKey.OpenSubKey("OpenWithList");
		if (registryKey == null)
		{
			return new string[0];
		}
		return registryKey.GetSubKeyNames();
	}

	protected void SetOpenWithList(FileAssociationInfo file, string[] programList)
	{
		if (!file.Exists)
		{
			throw new Exception("扩展不存在");
		}
		RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
		RegistryKey registryKey = classesRoot.OpenSubKey(file.extension, writable: true);
		RegistryKey registryKey2 = registryKey.OpenSubKey("OpenWithList", writable: true);
		if (registryKey2 != null)
		{
			registryKey.DeleteSubKeyTree("OpenWithList");
		}
		registryKey = registryKey.CreateSubKey("OpenWithList");
		foreach (string subkey in programList)
		{
			registryKey.CreateSubKey(subkey);
		}
		ShellNotification.NotifyOfChange();
	}

	protected PerceivedTypes GetPerceivedType(FileAssociationInfo file)
	{
		if (!file.Exists)
		{
			throw new Exception("扩展不存在");
		}
		object obj = registryWrapper.Read(file.extension, "PerceivedType");
		PerceivedTypes result = PerceivedTypes.None;
		if (obj == null)
		{
			return result;
		}
		try
		{
			result = (PerceivedTypes)Enum.Parse(typeof(PerceivedTypes), obj.ToString(), ignoreCase: true);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.ToString());
		}
		return result;
	}

	protected void SetPerceivedType(FileAssociationInfo file, PerceivedTypes type)
	{
		if (!file.Exists)
		{
			throw new Exception("扩展不存在");
		}
		registryWrapper.Write(file.extension, "PerceivedType", type.ToString());
		ShellNotification.NotifyOfChange();
	}

	protected Guid GetPersistentHandler(FileAssociationInfo file)
	{
		if (!file.Exists)
		{
			throw new Exception("扩展不存在");
		}
		object obj = registryWrapper.Read(file.extension + "\\PersistentHandler", string.Empty);
		if (obj == null)
		{
			return default(Guid);
		}
		return new Guid(obj.ToString());
	}

	protected void SetPersistentHandler(FileAssociationInfo file, Guid persistentHandler)
	{
		if (!file.Exists)
		{
			throw new Exception("扩展不存在");
		}
		if (!(persistentHandler == Guid.Empty))
		{
			registryWrapper.Write(file.extension + "\\" + PersistentHandler, string.Empty, persistentHandler);
			ShellNotification.NotifyOfChange();
		}
	}

	protected string GetContentType(FileAssociationInfo file)
	{
		if (!file.Exists)
		{
			throw new Exception("扩展不存在");
		}
		object obj = registryWrapper.Read(file.extension, "Content Type");
		if (obj == null)
		{
			return string.Empty;
		}
		return obj.ToString();
	}

	protected void SetContentType(FileAssociationInfo file, string type)
	{
		if (!file.Exists)
		{
			throw new Exception("扩展不存在");
		}
		registryWrapper.Write(file.extension, "Content Type", type);
		ShellNotification.NotifyOfChange();
	}

	protected string GetProgID(FileAssociationInfo file)
	{
		if (!file.Exists)
		{
			throw new Exception("扩展不存在");
		}
		object obj = registryWrapper.Read(file.extension, string.Empty);
		if (obj == null)
		{
			return string.Empty;
		}
		return obj.ToString();
	}

	protected void SetProgID(FileAssociationInfo file, string progId)
	{
		if (!file.Exists)
		{
			throw new Exception("扩展不存在");
		}
		registryWrapper.Write(file.extension, string.Empty, progId);
		ShellNotification.NotifyOfChange();
	}

	protected void Create(FileAssociationInfo file)
	{
		if (file.Exists)
		{
			file.Delete();
		}
		RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
		classesRoot.CreateSubKey(file.extension);
	}

	protected void Delete(FileAssociationInfo file)
	{
		if (!file.Exists)
		{
			throw new Exception("密钥未找到.");
		}
		RegistryKey classesRoot = Microsoft.Win32.Registry.ClassesRoot;
		classesRoot.DeleteSubKeyTree(file.extension);
		ShellNotification.NotifyOfChange();
	}
}
