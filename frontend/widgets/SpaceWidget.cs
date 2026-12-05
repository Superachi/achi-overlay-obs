using Godot;

// A see-through black box that marks where the OBS game capture goes,
// so the rest can be arranged around it.
public partial class SpaceWidget : BoxWidget
{
	private const string StripeShader = "res://frontend/widgets/space_stripes.gdshader";

	// Looks defined in theme.tres.
	private readonly Label _label = new()
	{
		ThemeTypeVariation = "SpaceLabel",
		HorizontalAlignment = HorizontalAlignment.Center,
		VerticalAlignment = VerticalAlignment.Center,
		// A small box cuts the text off instead of growing around it.
		ClipText = true
	};
	// The size on screen the label was last written for.
	private Vector2 _shownSize;

	public const string TypeId = "space";
	protected override string Type => TypeId;

	public SpaceWidget() : base(1465, 830) { }

	// A plain box looks the same either way round.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	public override void _Ready()
	{
		var box = new Panel { ThemeTypeVariation = "SpacePanel" };
		Content.AddChild(box);
		box.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		AddStripes(box);

		Content.AddChild(_label);
		UpdateLabel();
	}

	// Every frame, as the scale can change at any time.
	public override void _Process(double delta)
	{
		if (Bounds.Size != _shownSize)
			UpdateLabel();
	}

	private void AddStripes(Control box)
	{
		var material = new ShaderMaterial { Shader = GD.Load<Shader>(StripeShader) };
		material.SetShaderParameter("stripe_color", box.GetThemeColor("stripe", "SpacePanel"));

		var stripes = new ColorRect { Material = material };
		box.AddChild(stripes);
		stripes.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}

	private void UpdateLabel()
	{
		_shownSize = Bounds.Size;
		int width = Mathf.RoundToInt(_shownSize.X);
		int height = Mathf.RoundToInt(_shownSize.Y);

		// The ratio is from the unscaled size, so rounding can't change it.
		_label.Text = $"Reserved space\n{width} x {height}\n{AspectRatio.Describe((int)Width, (int)Height)}";
		// Scaled the opposite way, so the text stays the same size and sharp.
		_label.Scale = Vector2.One / Scale;
		_label.Size = _shownSize;
	}
}
