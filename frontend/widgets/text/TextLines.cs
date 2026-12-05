using System;
using Godot;

// The underline and strikethrough of a StyledLabel. Godot's own are thin, half
// see-through and without an outline, so they are drawn here instead. One draws the
// outline of the lines, behind the letters, and one the lines themselves, on top.
public partial class TextLines : Node2D
{
	// The thickness as a part of the text size.
	private const float Thickness = 1f / 14;
	private const float BoldFactor = 1.5f;
	// How far Godot's outline sticks out around a letter, per step of its outline_size.
	private const float OutlineReach = 1f / 4;

	private readonly RichTextLabel _label;
	private readonly TextStyle _style;
	private readonly bool _outline;

	// Godot needs a constructor without parameters.
	public TextLines() : this(new RichTextLabel(), new TextStyle(), false) { }

	public TextLines(RichTextLabel label, TextStyle style, bool outline)
	{
		_label = label;
		_style = style;
		_outline = outline;
		ShowBehindParent = outline;
	}

	public override void _Draw()
	{
		if ((_outline && !_style.Outline) || (!_style.Underline && !_style.Strikethrough))
			return;

		Font font = _style.CreateFont();
		float thickness = Math.Max(1, Mathf.Round(
			_style.Size * Thickness * (_style.Bold ? BoldFactor : 1)));

		// Per line as shown, so wrapped text gets a line under each part.
		for (int line = 0; line < _label.GetLineCount(); line++)
		{
			float width = _label.GetLineWidth(line);
			// Godot draws no paragraph that starts below the label, so it gets no lines either.
			int paragraph = _label.GetCharacterParagraph(_label.GetLineRange(line).X);
			if (width <= 0 || _label.GetParagraphOffset(paragraph) >= _label.Size.Y)
				continue;

			float top = _label.GetLineOffset(line);
			if (_style.Underline)
			{
				float baseline = top + font.GetAscent(_style.Size);
				Line(baseline + font.GetUnderlinePosition(_style.Size), width, thickness);
			}

			if (_style.Strikethrough)
				Line(top + _label.GetLineHeight(line) / 2f, width, thickness);
		}
	}

	// Where a line of text of this width starts, following the label's alignment.
	private float Left(float width) => _label.HorizontalAlignment switch
	{
		HorizontalAlignment.Center => Mathf.Floor((_label.Size.X - width) / 2),
		HorizontalAlignment.Right => _label.Size.X - width,
		_ => 0,
	};

	// A line under or through a line of text, centred on y.
	private void Line(float y, float width, float thickness)
	{
		var rect = new Rect2(Left(width), Mathf.Round(y - thickness / 2), width, thickness);
		if (!_outline)
		{
			DrawRect(rect, _style.Colour);
			return;
		}

		// In whole pixels: with a part of one, one side comes out thinner than the other.
		float reach = Math.Max(1, Mathf.Round(_style.OutlineThickness * OutlineReach));
		DrawRect(rect.Grow(reach), _style.OutlineColour);
	}
}
