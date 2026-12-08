// The window title widget's config menu.
public partial class WindowTitleWidget
{
	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		return [
			new ConfigTab("Content", [new ConfigGroup(null, ContentRows(actions))],
				"Which window's title is shown"),
			new ConfigTab("Text", [
				new ConfigGroup(null, TextStyleRows.Create(Style, (property, value, scrolled) =>
					actions.SetSetting(this, Style, property, value, scrolled))),
			], "How the text looks"),
			new ConfigTab("Animation", TextAnimationRows.Create(this, actions, Letters),
				"How the letters move"),
			MotionTab(actions),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))], "The widget itself"),
		];
	}

	private ConfigTab MotionTab(WidgetActions actions)
	{
		var preview = new ButtonProperty("Preview", () =>
		{
			if (IsDrawn)
				_swap.Replay();
		})
		{
			Tooltip = "Lets the shown title leave and come in again, as when it changes.",
		};

		return new ConfigTab("Motion", [
			new ConfigGroup(null, [preview]),
			new ConfigGroup("Enter", MotionRows.Create(this, actions, Enter, "Slide from",
				withSound: false)),
			new ConfigGroup("Leave", MotionRows.Create(this, actions, Exit, "Slide to",
				withSound: false)),
		], "How a new title replaces the old one");
	}

	private WidgetProperty[] ContentRows(WidgetActions actions)
	{
		var list = new LinkedWindow("Open windows",
			() => new WindowPicker(() => _follower.Handle, window => Pick(actions, window)));

		return [
			new LinkedProperty("Choose window", list)
			{
				Tooltip = "Pick the window whose title to show. The list shows all your window "
					+ "titles, also on stream while it is open.",
			},
			new TextProperty("Filter out", () => FilterOut,
				text => actions.SetSetting(this, this, PropertyName.FilterOut, text), Multiline: true)
			{
				Tooltip = "Phrases to remove from the title, one per line. Capitals don't matter.",
			},
			new ToggleProperty("Keep text when closed", () => KeepText,
				on => actions.SetSetting(this, this, PropertyName.KeepText, on), false)
			{
				Tooltip = "On: the last title stays after the window closes. Off: the text is cleared.",
			},
		];
	}

	// Another window of the same program changes no setting, so adds no undo step.
	private void Pick(WidgetActions actions, WindowInfo window)
	{
		_follower.Pick(window);
		actions.SetSetting(this, this, PropertyName.Program, window.Program);
	}
}
