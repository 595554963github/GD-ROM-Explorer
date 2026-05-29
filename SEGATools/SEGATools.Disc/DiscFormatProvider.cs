using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using SEGATools.FileFormat;
using SEGATools.Properties;

namespace SEGATools.Disc;

public class DiscFormatProvider : Component
{
	private static readonly Logger.ILog logger = Logger.CreateLog();

	private static readonly string FILEFORMAT_NAMESPACE = "GDRomExplorer.ImageFileFormat";


	private static List<IImageFileFormat> fileFormats;

	private IContainer components;

	public List<IImageFileFormat> SupportedFileFormat => fileFormats.ToList();

	public DiscFormatProvider()
	{
		InitializeComponent();
		if (fileFormats == null)
		{
			LoadImageFileFormatAssemblies();
		}
	}

	public DiscFormatProvider(IContainer container)
	{
		container.Add(this);
		InitializeComponent();
		if (fileFormats == null)
		{
			LoadImageFileFormatAssemblies();
		}
	}

	public string GetFileDialogFilters(params string[] fileExtensionFilters)
	{
		int num = 0;
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (IImageFileFormat fileFormat in fileFormats)
		{
			string[] array = fileFormat.FileExtentions;
			if (fileExtensionFilters != null && fileExtensionFilters.Length > 0)
			{
				array = fileFormat.FileExtentions.Where((string extension) => fileExtensionFilters.Contains(extension)).ToArray();
			}
			for (int i = 0; i < array.Length; i++)
			{
				list.Add(fileFormat.FileExtentionDescriptions[i]);
				string item = $"*{fileFormat.FileExtentions[i]}";
				list.Add(item);
				list2.Add(item);
				num++;
			}
		}
		if (num > 1)
		{
			list.Insert(0, string.Join(";", list2.ToArray()));
			list.Insert(0, Resources.DiscFormatProviderAllExtensions);
		}
		return string.Join("|", list.ToArray());
	}

	public int GetFileFormatIndex(IImageFileFormat imageFileFormat)
	{
		return fileFormats.IndexOf(imageFileFormat) + 2;
	}

	public bool IsFileExtensionSupported(string fileExtension)
	{
		return FindImageFileFormatForFileExtension(fileExtension) != null;
	}

	public IImageFileFormat FindImageFileFormatForFileExtension(string fileExtension)
	{
		if (string.IsNullOrEmpty(fileExtension))
		{
			return null;
		}
		return fileFormats.Find((IImageFileFormat imageFileFormat) => new List<string>(imageFileFormat.FileExtentions).Contains<string>(fileExtension, StringComparer.InvariantCultureIgnoreCase));
	}

	public string GetDescriptionForFileExtension(string extension, IImageFileFormat imageFileFormat)
	{
		for (int i = 0; i < imageFileFormat.FileExtentions.Length; i++)
		{
			if (imageFileFormat.FileExtentions[i].Equals(extension, StringComparison.InvariantCultureIgnoreCase))
			{
				return imageFileFormat.FileExtentionDescriptions[i];
			}
		}
		return string.Empty;
	}

	private static void LoadImageFileFormatAssemblies()
	{
		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		LoadImageFileFormatAssembliesFromPluginPath(directoryName);
	}

	private static void LoadImageFileFormatAssembliesFromPluginPath(string path)
	{
		fileFormats = new List<IImageFileFormat>();
		List<Type> list = new List<Type>();
		string[] files = Directory.GetFiles(path, "*.dll");
		foreach (string path2 in files)
		{
			try
			{
				Assembly assembly = Assembly.LoadFrom(path2);
				Type[] types;
				try
				{
					types = assembly.GetTypes();
				}
				catch (ReflectionTypeLoadException ex)
				{
					types = ex.Types.Where(t => t != null).ToArray()!;
				}
				var collection = (from t in types
					where t.IsClass && !t.IsAbstract && t.Namespace != null && t.Namespace.StartsWith("GDRomExplorer.ImageFileFormat") && typeof(IImageFileFormat).IsAssignableFrom(t)
					select t).ToList();
				list.AddRange(collection);
			}
			catch (BadImageFormatException)
			{
				continue;
			}
			catch
			{
				continue;
			}
		}
		logger.InfoFormat("找到要加载的{0}文件格式", list.Count);
		foreach (Type item in list)
		{
			try
			{
				IImageFileFormat imageFileFormat = (IImageFileFormat)Activator.CreateInstance(item, true);
				if (fileFormats.Contains(imageFileFormat))
				{
					logger.WarnFormat("文件格式{0}已加载", item.Name);
					continue;
				}
				imageFileFormat.PluginAssemblyFileName = item.Assembly.Location;
				fileFormats.Add(imageFileFormat);
				logger.InfoFormat("已加载文件格式{0}", item.Name);
			}
			catch (Exception arg)
			{
				logger.ErrorFormat("无法加载文件格式{0}: {1}", item.Name, arg);
			}
		}
		fileFormats = fileFormats.Distinct().ToList();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		components = new Container();
	}
}
