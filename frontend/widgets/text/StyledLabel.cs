using System;
using Godot;

// Plain text in a TextStyle. Follows the style as it changes, also by undo and redo.
// The text is added as it is, never read as BBCode.
public partial class StyledLabel : RichTextLabel
{
	private readonly TextStyle _style;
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
		if (_style.Underline)
			PushUnderline();
		if (_style.Strikethrough)
			PushStrikethrough();

		AddText(_value);

		// Closes whatever was opened.
		if (_style.Strikethrough)
			Pop();
		if (_style.Underline)
			Pop();
	}
}
