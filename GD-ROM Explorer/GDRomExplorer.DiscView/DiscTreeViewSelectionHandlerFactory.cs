using System.Windows.Forms;
using GDRomExplorer.UserControls;
using ImageReader.ISO9660.DirectoryRecords;
using SEGATools.DiscFileSystem;
using SEGATools.Security;

namespace GDRomExplorer.DiscView;

public class DiscTreeViewSelectionHandlerFactory : DiscSelectionHandlerFactory<TreeView>
{
	public DiscTreeViewSelectionHandlerFactory(DiscViewExplorer Context, TreeView Control)
		: base(Context, Control)
	{
	}

	private DiscViewSelection<IDiscFileSystem> newSelectionHandlers(IDiscFileSystem discFileSystem)
	{
		return DiscViewSelection<IDiscFileSystem>.NewHandlersForTreeView(Context.Disc_AfterSelectHandler, Context.Disc_MouseRightClickHandler, null, discFileSystem);
	}

	private DiscViewSelection<DirectoryRecord> newSelectionHandlers(DirectoryRecord DirectoryRecord)
	{
		return DiscViewSelection<DirectoryRecord>.NewHandlersForTreeView(Context.DirectoryRecord_AfterSelectClickHandler, Context.DirectoryRecord_MouseRightClickHandler, null, DirectoryRecord);
	}

	private DiscViewSelection<InitialProgramExtended> newSelectionHandlers(InitialProgramExtended InitialProgram)
	{
		return DiscViewSelection<InitialProgramExtended>.NewHandlersForTreeView(Context.InitialProgram_AfterSelectHandler, Context.InitialProgram_MouseRightClickHandler, Context.InitialProgram_MouseDoubleLeftClicksHandler, InitialProgram);
	}

	private DiscViewSelection<IDiscSession> newSelectionHandlers(IDiscSession DiscSession)
	{
		return DiscViewSelection<IDiscSession>.NewHandlersForTreeView(Context.DiscSession_AfterSelectHandler, Context.DiscSession_MouseRightClickHandler, null, DiscSession);
	}

	private DiscViewSelection<IDiscTrack> newSelectionHandlers(IDiscTrack DiscTrack)
	{
		return DiscViewSelection<IDiscTrack>.NewHandlersForTreeView(Context.DiscTrack_AfterSelectHandler, Context.DiscTrack_MouseRightClickHandler, null, DiscTrack);
	}

	public override IDiscViewSelection newSelectionHandlers(object Handle)
	{
		if (Handle is IDiscFileSystem)
		{
			IDiscFileSystem discFileSystem = Handle as IDiscFileSystem;
			return newSelectionHandlers(discFileSystem);
		}
		if (Handle is IDiscSession)
		{
			IDiscSession discSession = Handle as IDiscSession;
			return newSelectionHandlers(discSession);
		}
		if (Handle is IDiscTrack)
		{
			IDiscTrack discTrack = Handle as IDiscTrack;
			return newSelectionHandlers(discTrack);
		}
		if (Handle is InitialProgramExtended)
		{
			InitialProgramExtended initialProgram = Handle as InitialProgramExtended;
			return newSelectionHandlers(initialProgram);
		}
		if (Handle is DirectoryRecord)
		{
			DirectoryRecord directoryRecord = Handle as DirectoryRecord;
			return newSelectionHandlers(directoryRecord);
		}
		return null;
	}
}
