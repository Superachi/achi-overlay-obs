using Godot;

// A StyledLabel kept in the middle of this node, as wide as it, with lines centred.
public partial class CenteredText : CenterContainer
{
	// Godot needs a constructor without parameters.
	public CenteredText() : this(new TextStyle()) { }

	public CenteredText(TextStyle style, TextAnimation animation = null)
	{
		MouseFilter = MouseFilterEnum.Ignore;
		Label = new StyledLabel(style, animation)
		{
			FitContent = true,
			HorizontalAlignment = HorizontalAlignment.Center,
		};
		AddChild(Label);
		Resized += () => Label.CustomMinimumSize = new Vector2(Size.X, 0);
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
