using System;
using System.Runtime.InteropServices;
using Godot;

// Changes where our window sits among other windows. Windows only.
public static class WindowOrder
{
	private static readonly Logger _log = Log.For("Window");

	private static readonly IntPtr Bottom = new(1); // HWND_BOTTOM
	private const uint NoSize = 0x0001;
	private const uint NoMove = 0x0002;
	private const uint NoActivate = 0x0010;

	public static bool IsSupported => OperatingSystem.IsWindows();

	// Puts the window behind all others, without minimising it.
	public static void SendToBack()
	{
		long handle = DisplayServer.WindowGetNativeHandle(DisplayServer.HandleType.WindowHandle);

		if (!SetWindowPos(new IntPtr(handle), Bottom, 0, 0, 0, 0, NoSize | NoMove | NoActivate))
			_log.Warning("Could not send the window back, error {Error}", Marshal.GetLastWin32Error());

		// Moving back keeps the focus, so one taskbar click would not bring us
		// forward again. Giving the focus to the desktop fixes that.
		if (!SetForegroundWindow(GetShellWindow()))
			_log.Warning("Could not give up the focus");
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetWindowPos(
		IntPtr window, IntPtr insertAfter, int x, int y, int width, int height, uint flags);

	[DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr window);

	// The desktop's window.
	[DllImport("user32.dll")]
	private static extern IntPtr GetShellWindow();
}
