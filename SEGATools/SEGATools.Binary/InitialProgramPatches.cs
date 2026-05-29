using ImageReader.DiscSectors;

namespace SEGATools.Binary;

public class InitialProgramPatches
{
	private static int IP0000_REPEATED_TIME = 16;

	public static BinaryPatch[] RegionFreePatchesForTrack1
	{
		get
		{
			BinaryPatch[] array = new BinaryPatch[IP0000_REPEATED_TIME];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = RegionFreeFlagsPatch.Translate(i * DiscSectorCommon.LogicalSectorSize);
			}
			return array;
		}
	}

	public static BinaryPatch[] RegionFreePatchesForTrack3 => new BinaryPatch[4] { RegionFreeFlagsPatch, RegionJapanAreaProtectionSymbolsPatch, RegionUsaAreaProtectionSymbolsPatch, RegionEuropeAreaProtectionSymbolsPatch };

	public static BinaryPatch[] VGAFlagPatchesForTrack1
	{
		get
		{
			BinaryPatch[] array = new BinaryPatch[IP0000_REPEATED_TIME];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = VGAFlagPatch.Translate(i * DiscSectorCommon.LogicalSectorSize);
			}
			return array;
		}
	}

	public static BinaryPatch[] VGAFlagPatchesForTrack3 => new BinaryPatch[1] { VGAFlagPatch };

	public static BinaryPatch VGAFlagPatch => new BinaryPatch(61L, new byte[1] { 49 });

	public static BinaryPatch RegionFreeFlagsPatch => new BinaryPatch(48L, new byte[3] { 74, 85, 69 });

	public static BinaryPatch RegionJapanAreaProtectionSymbolsPatch => new BinaryPatch(14080L, new byte[32]
	{
		14, 160, 9, 0, 70, 111, 114, 32, 74, 65,
		80, 65, 78, 44, 84, 65, 73, 87, 65, 78,
		44, 80, 72, 73, 76, 73, 80, 73, 78, 69,
		83, 46
	});

	public static BinaryPatch RegionUsaAreaProtectionSymbolsPatch => new BinaryPatch(14112L, new byte[32]
	{
		14, 160, 9, 0, 70, 111, 114, 32, 85, 83,
		65, 32, 97, 110, 100, 32, 67, 65, 78, 65,
		68, 65, 46, 32, 32, 32, 32, 32, 32, 32,
		32, 32
	});

	public static BinaryPatch RegionEuropeAreaProtectionSymbolsPatch => new BinaryPatch(14144L, new byte[32]
	{
		14, 160, 9, 0, 70, 111, 114, 32, 69, 85,
		82, 79, 80, 69, 46, 32, 32, 32, 32, 32,
		32, 32, 32, 32, 32, 32, 32, 32, 32, 32,
		32, 32
	});
}
