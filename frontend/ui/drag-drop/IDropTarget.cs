using System;
using System.Runtime.InteropServices;

// Windows' interface for something files can be dragged onto. The data stays a
// bare pointer, as we mostly hand it on.
[ComImport, Guid("00000122-0000-0000-C000-000000000046")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IDropTarget
{
	[PreserveSig]
	int DragEnter(IntPtr data, uint keys, ScreenPoint point, ref uint effect);

	[PreserveSig]
	int DragOver(uint keys, ScreenPoint point, ref uint effect);

	[PreserveSig]
	int DragLeave();

	[PreserveSig]
	int Drop(IntPtr data, uint keys, ScreenPoint point, ref uint effect);
}

// Windows' POINTL.
[StructLayout(LayoutKind.Sequential)]
public struct ScreenPoint
{
	public int X;
	public int Y;
}
