using System.Runtime.InteropServices;

namespace ImageReader.ISO9660.VolumeDescriptors;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct VolumeDescriptor
{
	public const string VolumeDescriptorIdentifier = "CD001";

	public static readonly ushort VolumeDescriptorStartLba = 16;

	public static readonly ushort VolumeDescriptorSize = 2048;

	public static readonly byte VolumeDescriptorVersion = 1;

	public VolumeDescriptorType Type;

	[MarshalAs(UnmanagedType.ByValArray, SizeConst = 5)]
	public byte[] StandardIdentifier;

	public byte Version;
}
