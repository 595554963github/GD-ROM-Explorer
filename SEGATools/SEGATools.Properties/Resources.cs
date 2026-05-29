using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace SEGATools.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("SEGATools.Properties.Resources", typeof(Resources).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static string DiscFormatProviderAllExtensions => ResourceManager.GetString("DiscFormatProviderAllExtensions", resourceCulture);

	internal static string LibRefColumnBuildDate => ResourceManager.GetString("LibRefColumnBuildDate", resourceCulture);

	internal static string LibRefColumnName => ResourceManager.GetString("LibRefColumnName", resourceCulture);

	internal static string LibRefColumnVersion => ResourceManager.GetString("LibRefColumnVersion", resourceCulture);

	internal static string LibRefHint => ResourceManager.GetString("LibRefHint", resourceCulture);

	internal static string LibRefNoLibFound => ResourceManager.GetString("LibRefNoLibFound", resourceCulture);

	internal static string LibRefNumberPlurial => ResourceManager.GetString("LibRefNumberPlurial", resourceCulture);

	internal static string LibRefNumberSingle => ResourceManager.GetString("LibRefNumberSingle", resourceCulture);

	internal static string MRImageNoImageMessage => ResourceManager.GetString("MRImageNoImageMessage", resourceCulture);

	internal static string MRIpImageSegaCustomBranding => ResourceManager.GetString("MRIpImageSegaCustomBranding", resourceCulture);

	internal static string MRIpImageSegaLicense => ResourceManager.GetString("MRIpImageSegaLicense", resourceCulture);

	internal static string MRIpImageSegaTM => ResourceManager.GetString("MRIpImageSegaTM", resourceCulture);

	internal static string SfdMRImageTitle => ResourceManager.GetString("SfdMRImageTitle", resourceCulture);

	internal static string TocColumnDataType => ResourceManager.GetString("TocColumnDataType", resourceCulture);

	internal static string TocColumnEnd => ResourceManager.GetString("TocColumnEnd", resourceCulture);

	internal static string TocColumnName => ResourceManager.GetString("TocColumnName", resourceCulture);

	internal static string TocColumnSize => ResourceManager.GetString("TocColumnSize", resourceCulture);

	internal static string TocColumnSizeInBytes => ResourceManager.GetString("TocColumnSizeInBytes", resourceCulture);

	internal static string TocColumnSizeInSectors => ResourceManager.GetString("TocColumnSizeInSectors", resourceCulture);

	internal static string TocColumnStart => ResourceManager.GetString("TocColumnStart", resourceCulture);

	internal static string TocHint => ResourceManager.GetString("TocHint", resourceCulture);

	internal static string TocNoTrackFound => ResourceManager.GetString("TocNoTrackFound", resourceCulture);

	internal static string TocTrackNumberPlurial => ResourceManager.GetString("TocTrackNumberPlurial", resourceCulture);

	internal static string TocTrackNumberSingle => ResourceManager.GetString("TocTrackNumberSingle", resourceCulture);

	internal Resources()
	{
	}
}
