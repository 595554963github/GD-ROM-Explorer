using System.Runtime.InteropServices;

namespace SEGATools.Graphics;

[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 4)]
internal struct MRImageColor
{
	[FieldOffset(0)]
	internal byte Blue;

	[FieldOffset(1)]
	internal byte Green;

	[FieldOffset(2)]
	internal byte Red;

	[FieldOffset(3)]
	internal byte Alpha;
}
