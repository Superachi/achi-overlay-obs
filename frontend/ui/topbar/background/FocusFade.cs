using System;
using System.Runtime.InteropServices;
using Godot;

// How far the background has faded out while another program has focus:
// 0 is as set, 1 is gone. It waits a moment before fading out, so passing by
// another window doesn't flicker, and fades back in with the focus. See issue #86.
public class FocusFade
{
	private double _away;

	public bool Focused { get; private set; } = true;
	public float Amount { get; private set; }
	// Whether it is fading out, or gone: false again as soon as the focus is back.
	public bool Clearing { get; private set; }

	// The times are in seconds; a fade of 0 is at once.
	public void Update(double delta, bool enabled, double delay,
		double outTime, double inTime)
	{
		Focused = IsOurWindowInFront(Focused);
		_away = Focused ? 0 : _away + delta;

		if (!enabled)
		{
			Amount = 0;
			Clearing = false;
			return;
		}

		Clearing = !Focused && _away >= delay;
		double time = Clearing ? outTime : inTime;
		float step = time <= 0 ? 1 : (float)(delta / time);
		Amount = Mathf.MoveToward(Amount, Clearing ? 1 : 0, step);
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
