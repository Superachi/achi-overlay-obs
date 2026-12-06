using System;
using Godot;

// A box to type a colour in as hex, such as #1F1F21, with a reset button before it
// and after it a swatch of the colour, which opens a colour picker.
public partial class ColorField : HBoxContainer
{
	private static readonly Logger _log = Log.For("Edit");

	private static readonly Vector2 SwatchSize = new(40, 24);

	// See-through has a setting of its own, so no alpha.
	private readonly ColorPickerButton _swatch = new()
	{
		CustomMinimumSize = SwatchSize,
		SizeFlagsVertical = SizeFlags.ShrinkCenter,
		EditAlpha = false,
		EditIntensity = false
	};
	private readonly Func<Color> _get;
	private readonly Action<Color> _set;
	private readonly Action<Color> _preview;
	// The colour from before picking started, or null while not picking.
	private Color? _before;

	// Godot needs a constructor without parameters.
	public ColorField() { }

	public ColorField(Func<Color> get, Action<Color> set, Action<Color> preview, Color reset)
	{
		_get = get;
		_set = set;
		_preview = preview;
		_swatch.Color = get();
		// Made on the first press: a picker is the costliest part of a colour setting.
		_swatch.PickerCreated += () => Trim(_swatch.GetPicker());
		_swatch.ColorChanged += Pick;
		_swatch.PopupClosed += Commit;

		FieldStart.AddTo(this, () => set(reset), $"Reset to {Hex(reset)}");
		AddChild(new TextField(() => Hex(_get()), Apply) { SizeFlagsHorizontal = SizeFlags.ExpandFill });
		AddChild(_swatch);
	}

	// Follows changes made elsewhere, such as an undo.
	public override void _Process(double delta)
	{
		// Only on a change, as setting it moves the picker's cursors.
		Color color = _get();
		if (_swatch.Color != color)
			_swatch.Color = color;
	}

	// In case we are removed while the picker is still open.
	public override void _ExitTree()
	{
		Commit();
	}

	// Only the square, the hue bar and the eyedropper. The row has a hex box, and
	// swatches would not be saved.
	private static void Trim(ColorPicker picker)
	{
		picker.PickerShape = ColorPicker.PickerShapeType.HsvRectangle;
		picker.HexVisible = false;
		picker.SlidersVisible = false;
		picker.ColorModesVisible = false;
		picker.PresetsVisible = false;
	}

	private void Pick(Color color)
	{
		_before ??= _get();
		_preview(color);
	}

	// One change from the colour before to the one picked.
	private void Commit()
	{
		if (_before is not Color before)
			return;

		_before = null;
		Color picked = _get();
		// Put back first, as the history reads the old value from the settings.
		_preview(before);
		_set(picked);
	}

	private static string Hex(Color color)
	{
		return $"#{color.ToHtml(false).ToUpperInvariant()}";
	}

	// With or without the "#". Alpha is dropped.
	private void Apply(string text)
	{
		string hex = text.Trim();
		if (Color.HtmlIsValid(hex))
			_set(new Color(Color.FromHtml(hex), 1));
		else
			_log.Warning("\"{Text}\" is not a hex colour.", text);
	}
}
