using Godot;

// A StyledLabel kept in the middle of this node, as wide as it, with lines centred.
public partial class CenteredText : VBoxContainer
{
	// Godot needs a constructor without parameters.
	public CenteredText() : this(new TextStyle()) { }

	public CenteredText(TextStyle style, TextAnimation animation = null)
	{
		MouseFilter = MouseFilterEnum.Ignore;
		// The label gets our width, and none of its own to hold us to.
		Alignment = AlignmentMode.Center;
		// A text taller than we are sticks out above and below alike.
		GrowVertical = GrowDirection.Both;
		Label = new StyledLabel(style, animation)
		{
			FitContent = true,
			HorizontalAlignment = HorizontalAlignment.Center,
		};
		AddChild(Label);
	}

	public StyledLabel Label { get; }

	// Only a different text builds the label again, so this is fine every frame.
	public string Value
	{
		get => Label.Value;
		set
		{
			if (Label.Value != value)
				Label.Value = value;
		}
	}
}
