// A widget's sound setting as it is in its properties: changes go into the history,
// and Configure opens the sound's linked window.
public static class SoundRow
{
	public static SoundProperty Create(OverlayWidget widget, WidgetActions actions, string label,
		string tooltip, SoundSettings sound)
	{
		return new SoundProperty(label, sound,
			file => actions.SetSetting(widget, sound, SoundSettings.PropertyName.FileName, file),
			SoundWindow.For(widget, actions, label, sound))
		{
			Tooltip = tooltip,
		};
	}
}
