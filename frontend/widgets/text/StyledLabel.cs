using System;
using Godot;

// Plain text in a TextStyle. Follows the style as it changes, also by undo and redo.
// The text is added as it is, never read as BBCode.
public partial class StyledLabel : RichTextLabel
{
	private readonly TextStyle _style;
	private readonly TextLines[] _lines;
	private string _value = "";
	// What the label was last built for.
	private int _shown;
	private bool _built;

	// Godot needs a constructor without parameters.
	public StyledLabel() : this(new TextStyle()) { }

	public StyledLabel(TextStyle style)
	{
		_style = style;
		BbcodeEnabled = false;
		ScrollActive = false;
		// Or an outline is cut off at the edges.
		ClipContents = false;
		MouseFilter = MouseFilterEnum.Ignore;

		_lines = [new TextLines(this, style, true), new TextLines(this, style, false)];
		foreach (TextLines lines in _lines)
			AddChild(lines);
		// The lines follow whatever redraws the text, such as another width or alignment.
		Draw += RedrawLines;
	}

	// The text shown.
	public string Value
	{
		get => _value;
		set
		{
			_value = value ?? "";
			Rebuild();
		}
	}

	public override void _Ready()
	{
		Rebuild();
	}

	public override void _Process(double delta)
	{
		if (!_built || Signature() != _shown)
			Rebuild();
	}

	private int Signature() => HashCode.Combine(_style.Signature(), _value);

	private void Rebuild()
	{
		_shown = Signature();
		_built = true;

		_style.Apply(this);
		Clear();
		AddText(_value);
		RedrawLines();
	}

	private void RedrawLines()
	{
		foreach (TextLines lines in _lines)
			lines.QueueRedraw();
	}
}
