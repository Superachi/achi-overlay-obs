using System;
using Godot;

// The row of a MeterProperty: a level meter for the config menu. Keeps the microphone open
// only while it is on screen and its widget is drawn.
public partial class MeterField : LevelMeter
{
	private readonly Func<float?> _threshold;
	private readonly Func<bool> _active;

	public MeterField(MeterProperty property)
	{
		_threshold = property.Threshold;
		_active = property.Active;
		CustomMinimumSize = new Vector2(0, 50);
	}

	public override void _Process(double delta)
	{
		Microphone microphone = Microphone.Instance;
		if (microphone is null || !IsVisibleInTree())
			return;

		if (_active())
			microphone.Need();

		// Not asked for, or just opened: an empty bar, with no message.
		bool live = _active() && microphone.Status == MicrophoneStatus.Listening;
		string message = _active() ? MicrophoneMessages.For(microphone.Status) : "Widget is hidden";
		Show(live ? microphone.LevelDb : AudioLevel.Floor, live ? microphone.PeakDb : AudioLevel.Floor,
			message, _threshold());
	}
}
