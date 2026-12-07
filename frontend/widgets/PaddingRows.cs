using Godot;

// The settings of a PaddingStyle. No sliders that preview: in a box that grows, such as a
// chat card, a passing large value can push content out for good.
public static class PaddingRows
{
	public static WidgetProperty[] Create(OverlayWidget widget, WidgetActions actions,
		PaddingStyle padding)
	{
		NumberProperty Number(string label, string tooltip, StringName property, bool separate) =>
			new(label, 0, PaddingStyle.Most, 1, () => padding.Get(property).AsSingle(),
				(value, scrolled) => actions.SetSetting(widget, padding, property, (float)value, scrolled),
				Reset: 0)
			{
				Tooltip = tooltip,
				Shown = () => padding.Separate == separate,
			};

		return [
			Number("Padding", "Extra room inside every edge, in pixels.",
				PaddingStyle.PropertyName.All, false),
			new ToggleProperty("Separate padding", () => padding.Separate,
				on => actions.SetSetting(widget, padding, PaddingStyle.PropertyName.Separate, on), false)
			{
				Tooltip = "Gives each side a padding of its own.",
			},
			Number("Left padding", "Extra room inside the left edge, in pixels.",
				PaddingStyle.PropertyName.Left, true),
			Number("Top padding", "Extra room inside the top edge, in pixels.",
				PaddingStyle.PropertyName.Top, true),
			Number("Right padding", "Extra room inside the right edge, in pixels.",
				PaddingStyle.PropertyName.Right, true),
			Number("Bottom padding", "Extra room inside the bottom edge, in pixels.",
				PaddingStyle.PropertyName.Bottom, true),
		];
	}
}
