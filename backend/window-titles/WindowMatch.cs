using System;
using System.Collections.Generic;
using System.Linq;

// Which window to follow when only the program is known, such as after a restart.
public static class WindowMatch
{
	// The program's first window in the list, or null if it has none.
	public static WindowInfo Find(IEnumerable<WindowInfo> windows, string program)
	{
		return windows.FirstOrDefault(window =>
			window.Program.Equals(program, StringComparison.OrdinalIgnoreCase));
	}
}
