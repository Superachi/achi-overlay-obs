using Godot;
using System;

public partial class ChatMessageVisual : MarginContainer
{
	private string _message = "";
	private RichTextLabel _label;
	private bool _alignRight;
	private float _maxWidth = 400f;

	public bool AlignRight
	{
		get => _alignRight;
		set
		{
			_alignRight = value;
			ApplyAlignment();
		}
	}

	// The string shown by the label. BBCode tags are supported.
	[Export(PropertyHint.MultilineText)]
	public string Message
	{
		get => _message;
		set
		{
			_message = value ?? "";
			if (_label != null)
				_label.Text = _message;
		}
	}

	// Width at which the text wraps. The height grows to fit the text.
	[Export]
	public float MaxWidth
	{
		get => _maxWidth;
		set
		{
			_maxWidth = value;
			if (_label != null)
				_label.CustomMinimumSize = new Vector2(value, 0);
		}
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_label = new RichTextLabel
		{
			BbcodeEnabled = true,
			FitContent = true,
			ScrollActive = false,
			CustomMinimumSize = new Vector2(MaxWidth, 0),
			Text = _message
		};
		AddChild(_label);
		ApplyAlignment();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void ApplyAlignment()
	{
		if (_label != null)
			_label.HorizontalAlignment = _alignRight ? HorizontalAlignment.Right : HorizontalAlignment.Left;
	}

	// Sets the string shown by the label. Safe to call before the node is in the tree.
	public void SetMessage(string message)
	{
		Message = message;
	}

	// Removes this chat message and its label. The node is freed at the end of the frame.
	public void Delete()
	{
		QueueFree();
	}
}
