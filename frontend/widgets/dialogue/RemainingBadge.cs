using Godot;

// A small box with how many messages are still waiting, beside the role icon.
public partial class RemainingBadge : PanelContainer
{
	private readonly RemainingBadgeStyle _style;
	private readonly StyledLabel _label;

	// Godot needs a constructor without parameters.
	public RemainingBadge() { }

	public RemainingBadge(RemainingBadgeStyle style)
	{
		_style = style;
		ThemeTypeVariation = "ChatPanel";
		MouseFilter = MouseFilterEnum.Ignore;
		SizeFlagsVertical = SizeFlags.ShrinkCenter;
		AddChild(new Surface(style.Box));
		var margin = new MarginContainer { ThemeTypeVariation = "BadgeMargin" };
		AddChild(margin);
		// As wide as its number.
		_label = new StyledLabel(style.Text)
		{
			FitContent = true,
			AutowrapMode = TextServer.AutowrapMode.Off,
		};
		margin.AddChild(_label);
	}

	// total counts the messages shown before, the one shown and those waiting.
	public void Count(int waiting, int total)
	{
		var shown = (RemainingShown)_style.Shown;
		// A lone number says nothing once none are waiting.
		Visible = shown == RemainingShown.WaitingOfTotal
			|| (shown == RemainingShown.Waiting && waiting > 0);
		string text = shown == RemainingShown.WaitingOfTotal ? $"{waiting}/{total}" : $"{waiting}";
		if (_label.Value != text)
			_label.Value = text;
	}
}
