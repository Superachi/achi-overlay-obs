using System;
using Godot;

// Runs a step once, and keeps running it while Ctrl and a key are held:
// after a first wait, then quickly. We time it ourselves, not by the keyboard's
// repeat setting, so it is the same on every PC.
public partial class KeyRepeat : Node
{
	// Seconds.
	private const double FirstWait = 0.4;
	private const double Between = 0.08;

	private Key _key = Key.None;
	private Action _step;
	private double _wait;

	// Repeating stops for good once this returns false.
	public Func<bool> CanRepeat { get; set; } = () => true;

	public override void _Process(double delta)
	{
		if (_key == Key.None)
			return;

		if (!Input.IsKeyPressed(Key.Ctrl) || !Input.IsKeyPressed(_key) || !CanRepeat())
		{
			Stop();
			return;
		}

		_wait -= delta;
		if (_wait > 0)
			return;

		_wait = Between;
		_step();
	}

	public override void _Notification(int what)
	{
		// The release may never arrive once another program has the keyboard.
		if (what == NotificationWMWindowFocusOut)
			Stop();
	}

	// Replaces whatever was repeating.
	public void Start(Key key, Action step)
	{
		_key = key;
		_step = step;
		_wait = FirstWait;
		step();
	}

	private void Stop()
	{
		_key = Key.None;
	}
}
