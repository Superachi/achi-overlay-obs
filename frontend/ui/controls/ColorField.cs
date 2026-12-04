using System;
using Godot;

// A box to type a colour in as hex, such as #1F1F21, with a reset button before it
// and a swatch of the colour after it.
public partial class ColorField : HBoxContainer
{
	private const float SwatchSide = 24;

	private readonly ColorRect _swatch = new()
	{
		CustomMinimumSize = new Vector2(SwatchSide, SwatchSide),
		SizeFlagsVertical = SizeFlags.ShrinkCenter
	};
	private readonly Func<Color> _get;
	private readonly Action<Color> _set;

	// Godot needs a constructor without parameters.
	public ColorField() { }

	public ColorField(Func<Color> get, Action<Color> set, Color reset)
	{
		_get = get;
		_set = set;
		_swatch.Color = get();

		FieldStart.AddTo(this, () => set(reset), $"Reset to {Hex(reset)}");
		AddChild(new TextField(() => Hex(_get()), Apply) { SizeFlagsHorizontal = SizeFlags.ExpandFill });
		AddChild(_swatch);
	}

	// Follows changes made elsewhere, such as an undo.
	public override void _Process(double delta)
	{
		_swatch.Color = _get();
	}

	private static string Hex(Color color)
	{
		return $"#{color.ToHtml(false).ToUpperInvariant()}";
	}

	// With or without the "#". See-through has a setting of its own, so alpha is dropped.
	private void Apply(string text)
	{
		string hex = text.Trim();
		if (Color.HtmlIsValid(hex))
			_set(new Color(Color.FromHtml(hex), 1));
		else
			Log.Warning($"\"{text}\" is not a hex colour.");
	}
}
