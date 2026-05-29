using System.Collections.Generic;
using System.Windows.Forms;
using ImageReader.ISO9660.DirectoryRecords;
using SEGATools.Binary;
using SEGATools.DiscFileSystem;
using SEGATools.Security;

namespace GDRomExplorer.DiscView;

public class ExplorerTreeNodeFactory
{
	public static TreeNode CreateTree(IDiscFileSystem Disc)
	{
		TreeNode val = CreateTreeNode(Disc);
		foreach (IDiscSession session in Disc.Sessions)
		{
			TreeNode val2 = CreateTreeNode(session);
			val.Nodes.Add(val2);
			foreach (IDiscTrack track in session.Tracks)
			{
				TreeNode val3 = CreateTreeNode(track);
				val2.Nodes.Add(val3);
				if (track == session.FirstDataTrack)
				{
					if (session.BootStrap != null)
					{
						TreeNode val4 = CreateTreeNode(session.BootStrap, Disc);
						val3.Nodes.Add(val4);
					}
					if (session.RootDirectoryRecord != null)
					{
						string identifier = session.PrimaryVolumeDescriptor.Identifier;
						TreeNode val5 = CreateDiscFileSystemTree(session.RootDirectoryRecord, identifier);
						val3.Nodes.Add(val5);
					}
				}
			}
		}
		return val;
	}

	private static TreeNode CreateDiscFileSystemTree(DirectoryRecord RootDirectoryRecord, string RootDirectoryName)
	{
		TreeNode val = CreateTreeNode(RootDirectoryRecord, RootDirectoryName, 5, 5);
		CreateDiscFileSystemTreeRec(val);
		return val;
	}

	private static void CreateDiscFileSystemTreeRec(TreeNode ParentNode)
	{
		DirectoryRecord directoryRecord2 = ParentNode.Tag as DirectoryRecord;
		IList<DirectoryRecord> list = directoryRecord2.SubDirectories.FindAll((DirectoryRecord directoryRecord) => directoryRecord.IsDirectory);
		foreach (DirectoryRecord item in list)
		{
			TreeNode val = CreateTreeNode(item, 6, 7);
			ParentNode.Nodes.Add(val);
			CreateDiscFileSystemTreeRec(val);
		}
	}

	private static TreeNode CreateTreeNode(DirectoryRecord DirectoryRecord, int ImageIndex, int SelectedImageIndex)
	{
		return CreateTreeNode(DirectoryRecord, DirectoryRecord.Name, ImageIndex, SelectedImageIndex);
	}

	private static TreeNode CreateTreeNode(DirectoryRecord DirectoryRecord, string Name, int ImageIndex, int SelectedImageIndex)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Expected O, but got Unknown
		TreeNode val = new TreeNode(Name, ImageIndex, SelectedImageIndex);
		val.Name = Name;
		val.Tag = DirectoryRecord;
		val.ToolTipText = ExplorerToolTipFactory.CreateToolTipText(DirectoryRecord);
		return val;
	}

	private static TreeNode CreateTreeNode(InitialProgram InitialProgram, IDiscFileSystem Disc)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		List<SEGALibrary> sEGALibraries = Disc.GetSEGALibraries(InitialProgram);
		InitialProgramExtended initialProgramExtended = InitialProgramExtended.create(InitialProgram, sEGALibraries);
		TreeNode val = new TreeNode(initialProgramExtended.FileName, 4, 4);
		val.Name = initialProgramExtended.FileName;
		val.Tag = initialProgramExtended;
		return val;
	}

	private static TreeNode CreateTreeNode(IDiscTrack DiscTrack)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		TreeNode val = new TreeNode(DiscTrack.ToString());
		switch (DiscTrack.TrackData)
		{
		case TrackModeType.Data:
			val.ImageIndex = 2;
			val.ToolTipText = $"Data ({DiscTrack.Name})";
			break;
		case TrackModeType.Audio:
			val.ImageIndex = 3;
			val.ToolTipText = $"CD-DA ({DiscTrack.Name})";
			break;
		}
		val.Name = DiscTrack.Name;
		val.Tag = DiscTrack;
		val.SelectedImageIndex = val.ImageIndex;
		return val;
	}

	private static TreeNode CreateTreeNode(IDiscSession DiscSession)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		TreeNode val = new TreeNode(DiscSession.Name, 1, 1);
		val.Name = DiscSession.Name;
		val.Tag = DiscSession;
		return val;
	}

	private static TreeNode CreateTreeNode(IDiscFileSystem Disc)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		TreeNode val = new TreeNode(Disc.DiscName, 0, 0);
		val.Name = Disc.DiscName;
		val.Tag = Disc;
		return val;
	}
}
