// The linked window for tweaking one sound of a widget. Each change is its own step
// in the history.
public static class SoundWindow
{
	public static LinkedWindow For(OverlayWidget widget, WidgetActions actions, string label,
		SoundSettings sound)
	{
		return new LinkedWindow($"{WidgetTitle.Of(widget.Name)} - {label}", () =>
		{
			WidgetProperty[] settings = SoundRows.Create(sound,
				(property, value, scrolled) =>
					actions.SetSetting(widget, sound, property, value, scrolled));
			// There is no text area among them to be told about.
			return new ConfigPage(new ConfigTab(label, [new ConfigGroup(null, settings)]), _ => { })
			{
				Visible = true,
			};
		});
	}
}
