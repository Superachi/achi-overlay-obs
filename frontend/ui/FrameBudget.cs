using System;
using Godot;

// Spreads a long job over frames: as many steps as fit in this frame's time.
public static class FrameBudget
{
	// Runs step until the time is up. step returns false once nothing is left, and so
	// do we then. At least one step is run, however long it takes.
	public static bool Run(ulong microseconds, Func<bool> step)
	{
		ulong start = Time.GetTicksUsec();
		do
		{
			if (!step())
				return false;
		}
		while (Time.GetTicksUsec() - start < microseconds);

		return true;
	}
}
