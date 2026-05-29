using System;
using Microsoft.Win32;

namespace SEGATools.Registry;

internal class RegistryWrapper
{
	public object Read(string path, string valueName)
	{
		RegistryKey registryKey = Microsoft.Win32.Registry.ClassesRoot;
		string[] array = path.Split(new char[1] { '\\' });
		if (array == null || array.Length == 0)
		{
			return null;
		}
		for (int i = 0; i < array.Length; i++)
		{
			registryKey = registryKey.OpenSubKey(array[i]);
			if (registryKey == null)
			{
				return null;
			}
			if (i == array.Length - 1)
			{
				return registryKey.GetValue(valueName, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
			}
		}
		return null;
	}

	public void Write(string path, string valueName, object value)
	{
		RegistryKey registryKey = Microsoft.Win32.Registry.ClassesRoot;
		RegistryKey registryKey2 = registryKey;
		string[] array = path.Split(new char[1] { '\\' });
		if (array == null || array.Length == 0)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			registryKey = registryKey.OpenSubKey(array[i], writable: true);
			if (registryKey == null)
			{
				registryKey = registryKey2.CreateSubKey(array[i]);
			}
			if (i == array.Length - 1)
			{
				if (value is string)
				{
					registryKey.SetValue(valueName, value.ToString());
				}
				else if (value is uint || value.GetType().IsEnum)
				{
					object value2 = registryKey.GetValue(valueName, null);
					if (value2 == null)
					{
						registryKey.SetValue(valueName, value, RegistryValueKind.DWord);
					}
					else
					{
						switch (registryKey.GetValueKind(valueName))
						{
						case RegistryValueKind.DWord:
							registryKey.SetValue(valueName, value, RegistryValueKind.DWord);
							break;
						case RegistryValueKind.Binary:
						{
							uint num = (uint)value;
							byte[] array2 = new byte[4];
							array2[0] = (byte)(num & 0xFFu);
							array2[1] = (byte)((num & 0xFF00) >> 1);
							array2[2] = (byte)((num & 0xFF0000) >> 2);
							array2[3] = (byte)((num & 0xFF000000u) >> 3);
							array2[0] = (byte)(num & 0xFFu);
							array2[1] = (byte)((num & 0xFF00) >> 8);
							array2[2] = (byte)((num & 0xFF0000) >> 16);
							array2[3] = (byte)((num & 0xFF000000u) >> 24);
							registryKey.SetValue(valueName, array2, RegistryValueKind.Binary);
							break;
						}
						case RegistryValueKind.String:
							registryKey.SetValue(valueName, "x" + ((uint)value).ToString("X8"));
							break;
						}
					}
				}
				else if (value is Guid)
				{
					registryKey.SetValue(valueName, ((Guid)value).ToString("B"));
				}
			}
			registryKey2 = registryKey;
		}
		registryKey?.Close();
	}

	public void Delete(string path, string valueName)
	{
		RegistryKey registryKey = Microsoft.Win32.Registry.ClassesRoot;
		string[] array = path.Split(new char[1] { '\\' });
		if (array == null || array.Length == 0)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			registryKey = registryKey.OpenSubKey(array[i], writable: true);
			if (registryKey == null)
			{
				break;
			}
			if (i == array.Length - 1)
			{
				registryKey.DeleteValue(valueName, throwOnMissingValue: false);
			}
		}
	}
}
