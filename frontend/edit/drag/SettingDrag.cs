using System;
using Godot;

// Drags an integer setting of a widget, such as a border. The setting follows the
// mouse live; on release it goes through the history as one change.
public class SettingDrag : WidgetDrag
{
	private readonly GodotObject _settings;
	private readonly StringName _property;
	private readonly int _start;
	private readonly Func<Vector2, int> _valueAt;

	// valueAt gives the setting for a mouse position; the setting clamps it itself.
	public SettingDrag(OverlayWidget widget, GodotObject settings, StringName property, int start,
		Func<Vector2, int> valueAt) : base(widget)
	{
		_settings = settings;
		_property = property;
		_start = start;
		_valueAt = valueAt;
	}

	public override void Update(Vector2 mouse)
	{
		_settings.Set(_property, _valueAt(mouse));
	}

	public override void Finish(EditHistory history)
	{
		int end = _settings.Get(_property).AsInt32();
		// Back to the start first, so the history sees the change and can undo it.
		_settings.Set(_property, _start);
		history.SetSetting(Widget, _settings, _property, end);
	}
}
