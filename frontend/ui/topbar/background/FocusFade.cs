using System;
using System.Runtime.InteropServices;
using Godot;

// How far the background has faded out while another program has focus:
// 0 is as set, 1 is gone. It waits a moment first, so passing by another window
// doesn't flicker, and comes back at once with the focus. See issue #86.
public class FocusFade
{
	private double _away;

	public bool Focused { get; private set; } = true;
	public float Amount { get; private set; }

	// delay and duration are in seconds.
	public void Update(double delta, bool enabled, double delay, double duration)
	{
		Focused = IsOurWindowInFront(Focused);
		_away = Focused ? 0 : _away + delta;

		if (!enabled || Focused || _away < delay)
			Amount = 0;
		else
			Amount = duration <= 0 ? 1 : (float)Math.Min((_away - delay) / duration, 1);
	}

	// True while the foreground window belongs to this process, which includes
	// the file picker. Files being dragged in count too: Explorer has focus then.
	private static bool IsOurWindowInFront(bool before)
	{
		if (FileDrag.Files is not null)
			return true;

		if (!OperatingSystem.IsWindows())
			return Engine.GetMainLoop() is SceneTree tree && tree.Root.HasFocus();

		// There is none for a moment while switching windows.
		IntPtr front = GetForegroundWindow();
		if (front == IntPtr.Zero)
			return before;

		GetWindowThreadProcessId(front, out uint process);
		return process == (uint)System.Environment.ProcessId;
	}

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	[DllImport("user32.dll")]
	private static extern uint GetWindowThreadProcessId(IntPtr window, out uint process);
}
