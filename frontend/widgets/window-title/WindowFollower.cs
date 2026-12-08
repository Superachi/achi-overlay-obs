using System;

// Follows one window's title, reading it about every second. Without a window it looks
// for one of the same program. Not a node: its owner calls Update while the title is
// wanted. Programs are logged by name, titles by length only.
public class WindowFollower
{
	// Seconds between reads, somewhere in between so that several don't line up.
	private const double Shortest = 0.8;
	private const double Longest = 1.2;

	private static readonly Logger _log = Log.For("WindowTitle");

	private string _program = "";
	private WindowInfo _window;
	private double _wait;

	// As last read, also after the window closed.
	public string LastTitle { get; private set; } = "";

	// Whether there is a window being followed.
	public bool Found => _window is not null;

	// Zero without a window.
	public IntPtr Handle => _window?.Handle ?? IntPtr.Zero;

	public void Pick(WindowInfo window)
	{
		_log.Info("Picked a window of {Program}", window.Program);
		_program = window.Program;
		_window = window;
		LastTitle = window.Title;
		_wait = 0;
	}

	// So that the next Update reads at once.
	public void ReadSoon()
	{
		_wait = 0;
	}

	// program is the one that should be followed, empty for none. Undo can change it.
	public void Update(string program, double delta)
	{
		if (program != _program)
		{
			_program = program;
			_window = null;
			LastTitle = "";
			_wait = 0;
		}

		_wait -= delta;
		if (_wait > 0 || program == "")
			return;

		_wait = Shortest + Random.Shared.NextDouble() * (Longest - Shortest);
		Read();
	}

	private void Read()
	{
		if (_window is not null)
		{
			if (WindowTitles.TryRead(_window, out string title))
			{
				Show(title);
				return;
			}

			_log.Info("Lost the window of {Program}", _program);
			_window = null;
		}

		_window = WindowMatch.Find(WindowTitles.List(), _program);
		if (_window is null)
			return;

		_log.Info("Found a window of {Program}", _program);
		Show(_window.Title);
	}

	private void Show(string title)
	{
		if (title == LastTitle)
			return;

		LastTitle = title;
		_log.Debug("Title changed, {Length} characters", title.Length);
	}
}
