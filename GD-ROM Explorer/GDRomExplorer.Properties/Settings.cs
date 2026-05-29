using System.CodeDom.Compiler;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace GDRomExplorer.Properties;

[CompilerGenerated]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "11.0.0.0")]
internal sealed class Settings : ApplicationSettingsBase
{
	private static Settings defaultInstance = (Settings)(object)SettingsBase.Synchronized((SettingsBase)(object)new Settings());

	public static Settings Default => defaultInstance;

	[DebuggerNonUserCode]
	[DefaultSettingValue("https://www.paypal.com/cgi-bin/webscr?cmd=_s-xclick&hosted_button_id=982C3EY58BF8U")]
	[ApplicationScopedSetting]
	public string PayPalDonateUrl => (string)((SettingsBase)this)["PayPalDonateUrl"];

	[ApplicationScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("http://japanese-cake.livejournal.com/")]
	public string BlogUrl => (string)((SettingsBase)this)["BlogUrl"];

	[UserScopedSetting]
	[DebuggerNonUserCode]
	[DefaultSettingValue("True")]
	public bool ImageReaderComputePathTable
	{
		get
		{
			return (bool)((SettingsBase)this)["ImageReaderComputePathTable"];
		}
		set
		{
			((SettingsBase)this)["ImageReaderComputePathTable"] = value;
		}
	}
}
