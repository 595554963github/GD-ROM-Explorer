using System.Runtime.InteropServices;

namespace SEGATools.Graphics;

[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 28)]
internal struct MRImageHeader
{
	[FieldOffset(0)]
	internal int Size;

	[FieldOffset(8)]
	internal int Offset;

	[FieldOffset(12)]
	internal int Width;

	[FieldOffset(16)]
	internal int Height;

	[FieldOffset(24)]
	internal uint NumberOfColors;
}
