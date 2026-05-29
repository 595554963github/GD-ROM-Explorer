using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.Layout;
using GDRomExplorer.Resources;
using ImageReader.ISO9660.DirectoryRecords;
using SEGATools.DiscFileSystem;
using SEGATools.Security;

namespace GDRomExplorer.DiscView;

public class MenuItemFactory
{
	private UserActions Context;

	private ImageList ContextMenuImageList;

	public MenuItemFactory(UserActions Context, ImageList ImageList)
	{
		this.Context = Context;
		ContextMenuImageList = ImageList;
	}

	private ToolStripItem CreateMenuItem(string Text, int ImageIndex, EventHandler Handler)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		return (ToolStripItem)new ToolStripMenuItem(Text, ContextMenuImageList.Images[ImageIndex], Handler);
	}

	public ToolStripItem[] CreateDiscMenuItems(IDiscFileSystem Disc)
	{
		string contextMenuItemExportForGDEmu = Strings.ContextMenuItemExportForGDEmu;
		ToolStripItem val = CreateMenuItem(contextMenuItemExportForGDEmu, 0, Context.GetHandler(UserActions.Action.ExportForGDEmu));
		val.Enabled = Disc.CanBeExportedToGdi;
		val.Tag = Disc;
		return (ToolStripItem[])(object)new ToolStripItem[1] { val };
	}

	public ToolStripItem[] CreateDiscSessionMenuItems(IDiscSession Session)
	{
		ToolStripItem[] array = (ToolStripItem[])(object)new ToolStripItem[2]
		{
			CreateMenuItem(Strings.ContextMenuItemCreateCUE, 0, Context.GetHandler(UserActions.Action.CreateCueSheet)),
			default(ToolStripItem)
		};
		array[0].Enabled = Session.Disc.CanBeExportedToCueSheet && Session.Tracks.Count > 0;
		array[0].Tag = Session;
		array[1] = CreateMenuItem(Strings.ContextMenuItemConvertGDDA, 0, Context.GetHandler(UserActions.Action.ShowGDDAConversion));
		array[1].Enabled = Session.Disc.CanExtractData && Session.AudioTracks.Count > 0;
		array[1].Tag = Session;
		return array;
	}

	public ToolStripItem[] CreateDiscTrackMenuItems(IDiscTrack Track)
	{
		IList<ToolStripItem> list = new List<ToolStripItem>();
		string fileName = Path.GetFileName(Track.Name);
		_ = Track.Session.RootDirectoryRecord;
		ToolStripItem val = CreateMenuItem(string.Format(Strings.ContextMenuItemExtract, fileName), 0, Context.GetHandler(UserActions.Action.ExtractItem));
		val.Enabled = Track.Session.Disc.CanExtractData;
		val.Tag = Track;
		list.Add(val);
		if (Track.TrackData == TrackModeType.Data && Track == Track.Session.FirstDataTrack)
		{
			val = CreateMenuItem(Strings.ContextMenuItemGenerateSortFile, 1, Context.GetHandler(UserActions.Action.CreateSortFile));
			val.Tag = Track.Session;
			list.Add(val);
			val = CreateMenuItem(Strings.ContextMenuItemViewPvd, 3, Context.GetHandler(UserActions.Action.ShowPrimaryVolumeDescriptor));
			val.Tag = Track;
			list.Add(val);
		}
		else if (Track.TrackData == TrackModeType.Audio)
		{
			val = CreateMenuItem(string.Format(Strings.ContextMenuItemConvertAudio, fileName), 0, Context.GetHandler(UserActions.Action.ConvertGDDA));
			val.Enabled = Track.Session.Disc.CanExtractData;
			val.Tag = Track;
			list.Add(val);
		}
		return list.ToArray();
	}

	public ToolStripItem[] CreateInitialProgramMenuItems(InitialProgramExtended InitialProgramFile)
	{
		List<ToolStripItem> list = new List<ToolStripItem>();
		ToolStripItem val = CreateMenuItem(Strings.ContextMenuItemViewIP, 2, Context.GetHandler(UserActions.Action.ShowBootSector));
		val.Tag = InitialProgramFile;
		list.Add(val);
		val = CreateMenuItem(string.Format(Strings.ContextMenuItemExtractIP, InitialProgramFile.FileName), 0, Context.GetHandler(UserActions.Action.ExtractBootSector));
		val.Tag = InitialProgramFile;
		list.Add(val);
		return list.ToArray();
	}

	public ToolStripItem[] CreateFileExtractMenuItems(string ItemLabel, object Tag, bool SupportDecryption)
	{
		string.Format(Strings.ContextMenuItemExtract, ItemLabel);
		string.Format(Strings.ContextMenuItemDecryptAndExtract, ItemLabel);
		return CreateFileMenuItems(string.Format(Strings.ContextMenuItemExtract, ItemLabel), string.Format(Strings.ContextMenuItemDecryptAndExtract, ItemLabel), Tag, SupportDecryption);
	}

	public ToolStripItem[] CreateFileExtractContentMenuItems(string ItemLabel, object Tag)
	{
		return CreateFileMenuItems(string.Format(Strings.ContextMenuItemExtractContent, ItemLabel), string.Format(Strings.ContextMenuItemDecryptAndExtract, ItemLabel), Tag, SupportDecryption: false);
	}

	private ToolStripItem[] CreateFileMenuItems(string ExtractText, string DecryptExtractText, object Tag, bool SupportDecryption)
	{
		List<ToolStripItem> list = new List<ToolStripItem>();
		ToolStripItem val;
		if (SupportDecryption)
		{
			val = CreateMenuItem(DecryptExtractText, 0, Context.GetHandler(UserActions.Action.DecryptNaomiBinary));
			val.Tag = Tag;
			list.Add(val);
		}
		val = CreateMenuItem(ExtractText, 0, Context.GetHandler(UserActions.Action.ExtractItem));
		val.Tag = Tag;
		list.Add(val);
		return list.ToArray();
	}

	public ToolStripItem[] CreateDiscWithSessionTopMenuItem(IDiscFileSystem Disc)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		List<ToolStripItem> list = new List<ToolStripItem>();
		list.AddRange(CreateDiscMenuItems(Disc));
		list.Add((ToolStripItem)new ToolStripSeparator());
		foreach (IDiscSession session in Disc.Sessions)
		{
			ToolStripMenuItem val = new ToolStripMenuItem(session.Name);
			((ToolStripDropDownItem)val).DropDownItems.AddRange(CreateDiscSessionMenuItems(session));
			list.Add((ToolStripItem)(object)val);
		}
		return list.ToArray();
	}

	public ToolStripMenuItem CreateSelectionTopMenuItemForListView(ToolStripItem[] MenuItems)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		ToolStripMenuItem val = new ToolStripMenuItem(Strings.EditSelectionMenuItemName);
		((ToolStripDropDownItem)val).DropDownItems.AddRange(MenuItems);
		((ToolStripItem)val).Enabled = ((ArrangedElementCollection)((ToolStripDropDownItem)val).DropDownItems).Count > 0;
		return val;
	}

	public ToolStripItem[] CreateSelectionMenuItemsForListView(object NewSelection, IDiscFileSystem Disc)
	{
		ToolStripItem[] array = (ToolStripItem[])(object)new ToolStripItem[0];
		if (NewSelection is List<DirectoryRecord>)
		{
			List<DirectoryRecord> list = NewSelection as List<DirectoryRecord>;
			if (list.Count == 1)
			{
				DirectoryRecord directoryRecord = list[0];
				string itemLabel = ((directoryRecord == Disc.MainBinary) ? string.Format(Strings.ToolTipMainBinaryWithFormat, directoryRecord.Name) : directoryRecord.Name);
				bool supportDecryption = Disc.DiscType == DiscImageType.Naomi && directoryRecord == Disc.MainBinary;
				return CreateFileExtractMenuItems(itemLabel, NewSelection, supportDecryption);
			}
			return CreateFileExtractMenuItems(Strings.MsgBoxToolStripMenuSelectedFiles, NewSelection, SupportDecryption: false);
		}
		throw new NotSupportedException();
	}

	public ToolStripItem[] CreateSelectionDisabledTopMenuItem()
	{
		return (ToolStripItem[])(object)new ToolStripItem[0];
	}

	public static ToolStripMenuItem CreateEditSelectionTopMenuItem(ToolStripItem[] MenuItems)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		ToolStripMenuItem val = new ToolStripMenuItem(Strings.EditSelectionMenuItemName);
		if (MenuItems != null && MenuItems.Length > 0)
		{
			((ToolStripDropDownItem)val).DropDownItems.AddRange(MenuItems);
		}
		((ToolStripItem)val).Enabled = MenuItems != null && MenuItems.Length > 0;
		return val;
	}

	public static ToolStripMenuItem CreateEditDiscTopMenuItem(ToolStripItem[] MenuItems)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		ToolStripMenuItem val = new ToolStripMenuItem(Strings.EditDiscMenuItemName);
		((ToolStripDropDownItem)val).DropDownItems.AddRange(MenuItems);
		((ToolStripItem)val).Enabled = MenuItems != null && MenuItems.Length > 0;
		return val;
	}

	public static ToolStripItem[] CreateEditMenuItems(ToolStripItem[] DiscMenuItems, ToolStripItem[] SelectionMenuItems)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		ToolStripMenuItem val = CreateEditSelectionTopMenuItem(SelectionMenuItems);
		ToolStripMenuItem val2 = CreateEditDiscTopMenuItem(DiscMenuItems);
		return (ToolStripItem[])(object)new ToolStripItem[3]
		{
			(ToolStripItem)val,
			(ToolStripItem)new ToolStripSeparator(),
			(ToolStripItem)val2
		};
	}

	public ToolStripItem[] CreateSelectionMenuItemsForTreeView(object NewSelection)
	{
		ToolStripItem[] array = (ToolStripItem[])(object)new ToolStripItem[0];
		if (NewSelection is IDiscFileSystem)
		{
			return CreateDiscMenuItems(NewSelection as IDiscFileSystem);
		}
		if (NewSelection is IDiscSession)
		{
			return CreateDiscSessionMenuItems(NewSelection as IDiscSession);
		}
		if (NewSelection is IDiscTrack)
		{
			return CreateDiscTrackMenuItems(NewSelection as IDiscTrack);
		}
		if (NewSelection is InitialProgramExtended)
		{
			InitialProgramExtended initialProgramFile = NewSelection as InitialProgramExtended;
			return CreateInitialProgramMenuItems(initialProgramFile);
		}
		if (NewSelection is DirectoryRecord)
		{
			DirectoryRecord directoryRecord = NewSelection as DirectoryRecord;
			return CreateFileExtractContentMenuItems(directoryRecord.Name, directoryRecord.SubDirectories);
		}
		throw new NotSupportedException();
	}
}
