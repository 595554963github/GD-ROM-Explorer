using System.Collections.Generic;
using System.Linq;
using ImageReader.DiscSectors;
using SEGATools.Binary;
using SEGATools.DiscFileSystem;

namespace SEGATools.GDEmu;

internal class DiscTrackCopyInfo
{
	private HashSet<BinaryPatch> patchesApplied;

	public IDiscTrack SourceTrack { get; private set; }

	public IDiscTrack DestinationTrack { get; private set; }

	public int[] ModifiedSectors
	{
		get
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (BinaryPatch item in patchesApplied)
			{
				int num = (int)item.Offset / DiscSectorCommon.LogicalSectorSize;
				int num2 = (int)(item.Offset + item.Data.Length) / DiscSectorCommon.LogicalSectorSize;
				for (int i = num; i <= num2; i++)
				{
					hashSet.Add(i);
				}
			}
			return hashSet.ToArray();
		}
	}

	public static DiscTrackCopyInfo CreateFrom(IDiscTrack source, string newFileName)
	{
		return new DiscTrackCopyInfo(source, DiscTrack.CreateCopyFrom(source, newFileName));
	}

	private DiscTrackCopyInfo(IDiscTrack source, IDiscTrack destination)
	{
		SourceTrack = source;
		DestinationTrack = destination;
		patchesApplied = new HashSet<BinaryPatch>();
	}

	public void AddPatches(params BinaryPatch[] patches)
	{
		patchesApplied.UnionWith(patches);
	}
}
