// The settings rows of an AccentStyle, for any widget.
public static class AccentRows
{
	// label names the row of the effect, such as "Next message motion".
	public static WidgetProperty[] Create(OverlayWidget widget, WidgetActions actions,
		AccentStyle style, string label)
	{
		System.Func<bool> shown = () => (AccentEffect)style.Effect != AccentEffect.None;
		return [
			new ChoiceProperty(label, System.Enum.GetNames<AccentEffect>(), () => style.Effect,
				choice => actions.SetSetting(widget, style, AccentStyle.PropertyName.Effect, choice),
				Reset: (int)AccentEffect.None)
			{
				Tooltip = "A short movement of the whole box, played once. None keeps it still.",
			},
			ChatRows.Number(widget, actions, style, "Strength",
				"How big the movement is. 1 is the usual size.", AccentStyle.PropertyName.Strength,
				AccentStyle.MinStrength, AccentStyle.MaxStrength, 0.05, 1) with { Shown = shown },
			ChatRows.Number(widget, actions, style, "Duration",
				"How long the movement takes, in seconds.", AccentStyle.PropertyName.Duration,
				AccentStyle.MinDuration, AccentStyle.MaxDuration, 0.05, AccentStyle.DefaultDuration)
				with { Shown = shown },
		];
	}
}
