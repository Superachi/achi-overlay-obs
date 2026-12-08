using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;

// The windows of other programs and their titles, as Godot has no call for them.
// Windows only: elsewhere there are none. Titles can be private: they are never logged.
// Main thread only.
// Spec: https://github.com/Superachi/achi-overlay-obs/issues/81
public static class WindowTitles
{
	private const int ExtendedStyle = -20; // GWL_EXSTYLE
	private const int ToolWindow = 0x80; // WS_EX_TOOLWINDOW

	private static readonly Logger _log = Log.For("WindowTitle");
	// Process names by id, as asking for them is slow.
	private static readonly Dictionary<int, string> _names = new();
	// The windows of the last list, with their process ids.
	private static HashSet<(IntPtr, int)> _seen = [];
	private static bool _failed;

	// The visible windows with a title, without our own, the front one first.
	public static IReadOnlyList<WindowInfo> List()
	{
		if (!OperatingSystem.IsWindows())
			return [];

		try
		{
			List<(IntPtr Handle, int ProcessId, string Title)> found = Find();
			// Windows reuses process ids, so a known id may be another program by now.
			// That one has a window we haven't seen, so the names are read again then.
			if (found.Any(window => !_seen.Contains((window.Handle, window.ProcessId))))
				ReadNames();

			_seen = found.Select(window => (window.Handle, window.ProcessId)).ToHashSet();

			// A program that closed meanwhile has no name, and is left out.
			return found.Where(window => _names.ContainsKey(window.ProcessId))
				.Select(window => new WindowInfo(
					window.Handle, window.ProcessId, _names[window.ProcessId], window.Title))
				.ToArray();
		}
		catch (Exception exception)
		{
			// Once, not every second.
			if (!_failed)
				_log.Warning("Could not read the open windows: {Error}", exception.GetType().Name);

			_failed = true;
			return [];
		}
	}

	// The title the window has now. False once it no longer exists. A hidden or
	// minimised window still does.
	public static bool TryRead(WindowInfo window, out string title)
	{
		title = "";
		if (!OperatingSystem.IsWindows() || !IsWindow(window.Handle))
			return false;

		// Windows reuses handles, so it must still belong to the same program.
		GetWindowThreadProcessId(window.Handle, out int processId);
		if (processId != window.ProcessId)
			return false;

		title = TitleOf(window.Handle);
		return true;
	}

	private static List<(IntPtr, int, string)> Find()
	{
		var found = new List<(IntPtr, int, string)>();
		IntPtr desktop = GetShellWindow();

		EnumWindows((handle, _) =>
		{
			if (handle == desktop || !IsWindowVisible(handle)
				|| (GetWindowLongW(handle, ExtendedStyle) & ToolWindow) != 0)
				return true;

			GetWindowThreadProcessId(handle, out int processId);
			if (processId == Environment.ProcessId)
				return true;

			string title = TitleOf(handle);
			if (title != "")
				found.Add((handle, processId, title));

			return true;
		}, IntPtr.Zero);

		return found;
	}

	private static void ReadNames()
	{
		_names.Clear();
		foreach (Process process in Process.GetProcesses())
		{
			using (process)
			{
				try
				{
					_names[process.Id] = process.ProcessName;
				}
				// It closed while we were asking.
				catch (InvalidOperationException) { }
			}
		}
	}

	// On one line, whatever the program put in it.
	private static string TitleOf(IntPtr window)
	{
		int length = GetWindowTextLengthW(window);
		if (length <= 0)
			return "";

		var buffer = new char[length + 1];
		int read = GetWindowTextW(window, buffer, buffer.Length);
		return new string(buffer, 0, read).ReplaceLineEndings(" ");
	}

	private delegate bool EnumWindowsCallback(IntPtr window, IntPtr data);

	[DllImport("user32.dll")]
	private static extern bool EnumWindows(EnumWindowsCallback callback, IntPtr data);

	[DllImport("user32.dll")]
	private static extern bool IsWindow(IntPtr window);

	[DllImport("user32.dll")]
	private static extern bool IsWindowVisible(IntPtr window);

	[DllImport("user32.dll")]
	private static extern int GetWindowLongW(IntPtr window, int index);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetWindowTextLengthW(IntPtr window);

	[DllImport("user32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetWindowTextW(IntPtr window, [Out] char[] text, int size);

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr window, out int processId);

	// The desktop's window.
	[DllImport("user32.dll")]
	private static extern IntPtr GetShellWindow();
}
