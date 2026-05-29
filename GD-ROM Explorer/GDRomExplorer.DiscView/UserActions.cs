using System;
using System.Collections.Generic;

namespace GDRomExplorer.DiscView;

public class UserActions
{
	public enum Action
	{
		ExportForGDEmu,
		CreateCueSheet,
		ShowGDDAConversion,
		ShowBootSector,
		ExtractBootSector,
		ExtractItem,
		CreateSortFile,
		ShowPrimaryVolumeDescriptor,
		ConvertGDDA,
		DecryptNaomiBinary
	}

	private Dictionary<Action, EventHandler> EventHandlers = new Dictionary<Action, EventHandler>();

	public void SetHandler(Action Action, EventHandler Handler)
	{
		EventHandlers.Add(Action, Handler);
	}

	public EventHandler GetHandler(Action Action)
	{
		if (!EventHandlers.ContainsKey(Action))
		{
			throw new NotSupportedException("不支持的操作");
		}
		return EventHandlers[Action];
	}
}
