using System;
using Godot;

// Where the list is: against the left or right edge, as high as its rows need. It
// slides in and out with edit mode, and its header drags it to the other edge.
public partial class LayerList
{
	private const float GlideSpeed = 15;

	private readonly EdgeDrag _drag = new(sideways: true);
	private readonly TransitionStyle _style = new(GlideSpeed, Fade: false);
	private HBoxContainer _header;
	private Transition _glide;
	private bool _shown;
	// The edge it was dragged to, until it has left the old one.
	private bool? _movingToLeft;

	// Set before the list is added to the tree.
	public bool AtLeft { get; set; }

	// The part of the screen we may be in, such as clear of the top bar.
	public Func<Rect2> FreeArea { get; set; }

	// Slides in or out.
	public void SetShown(bool shown)
	{
		_shown = shown;
		_drag.Cancel();
		if (shown)
		{
			FollowEdge();
			_glide.Show();
		}
		else
		{
			_glide.Hide();
		}
	}

	private HBoxContainer CreateHeader()
	{
		_header = new HBoxContainer
		{
			MouseFilter = MouseFilterEnum.Stop,
			MouseDefaultCursorShape = CursorShape.Move,
		};
		_header.AddChild(new Label { Text = "Widgets", ThemeTypeVariation = "WindowTitle" });
		_header.GuiInput += @event =>
		{
			if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true } click)
				_drag.Press(click.GlobalPosition);
		};
		return _header;
	}

	private void SetUpPlace()
	{
		AddChild(_drag);
		_drag.Dropped += right => MoveTo(left: !right);
		_glide = Transition.Attach(this, _style);
		_glide.Hidden += FinishMove;
	}

	// Every frame, as the rows and the free area change.
	private void FollowEdge()
	{
		if (!_shown && !Visible)
			return;

		Rect2 free = FreeArea();
		// What is around the list, plus all of its rows, as far as there is room.
		float rows = _rows.GetCombinedMinimumSize().Y;
		float height = Mathf.Min(Size.Y - _scroll.Size.Y + rows, free.Size.Y - Padding * 2);
		Size = new Vector2(Width, height);

		float x = AtLeft ? free.Position.X + Padding : free.End.X - Width - Padding;
		float beyond = Width + Padding;
		_glide.Style = _style with { SlideFrom = new Vector2(AtLeft ? -beyond : beyond, 0) };
		_glide.Rest = new Vector2(x, free.Position.Y + Padding);
	}

	// Slides out first. FinishMove brings it in at the new edge.
	private void MoveTo(bool left)
	{
		if (left == AtLeft || !_shown)
			return;

		_movingToLeft = left;
		_glide.Hide();
	}

	private void FinishMove()
	{
		if (_movingToLeft is not bool left)
			return;

		_movingToLeft = null;
		AtLeft = left;
		ConfigLoader.SaveLayerListEdge(left ? "left" : "right");
		Log.Info($"widget list moved to the {(left ? "left" : "right")}");
		// Edit mode may have been switched off meanwhile.
		if (_shown)
			SetShown(true);
	}
}
