using System;
using Godot;

// Holds a control that can pop in after a delay. We keep its place in the layout,
// because containers reset the scale of their children; only what is inside scales.
public partial class PopInSlot : Control
{
	private readonly Control _content;
	private Transition _appearance;
	// Seconds until the content starts to appear, or null if it isn't waiting.
	private double? _wait;
	private const float CollapseSpeed = 20;
	// Set while the slot shrinks away after PopOut: 1 is its full height.
	private SmoothValue _collapse;
	private float _fullHeight;
	private Action _gone;

	// Godot needs a constructor without parameters.
	public PopInSlot() { }

	public PopInSlot(Control content)
	{
		_content = content;
		_appearance = Transition.Attach(content, TransitionStyle.Pop);
		_appearance.Snap(true);

		AddChild(content);
		content.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		// A plain Control does not take the size of its children by itself.
		content.MinimumSizeChanged += UpdateMinimumSize;
		// Grows from the middle.
		content.Resized += () => content.PivotOffset = content.Size / 2;
	}

	public override Vector2 _GetMinimumSize()
	{
		Vector2 size = _content.GetCombinedMinimumSize();
		if (_collapse is null)
			return size;

		// Shrinking away: what is left of the height we had.
		_fullHeight = Mathf.Max(_fullHeight, size.Y);
		return new Vector2(size.X, _fullHeight * _collapse.Current);
	}

	// Fades out and shrinks away, then calls gone, when the owner removes the slot.
	// False if it was already leaving, so gone is not called for this request.
	public bool PopOut(Action gone)
	{
		if (_gone is not null)
			return false;

		_gone = gone;
		_wait = null;
		_fullHeight = _content.GetCombinedMinimumSize().Y;
		ClipContents = true;

		// Not shown yet, so there is nothing to fade and no end of it to wait for.
		if (!_appearance.IsShowing && _appearance.Shown == 0)
		{
			StartCollapse();
			return true;
		}

		_appearance.Hidden += StartCollapse;
		_appearance.Hide();
		return true;
	}

	private void StartCollapse()
	{
		_collapse = new SmoothValue(CollapseSpeed, 1) { Target = 0 };
	}

	public override void _Process(double delta)
	{
		if (_collapse is not null)
		{
			_collapse.Update(delta);
			UpdateMinimumSize();
			if (_collapse.Current == 0)
			{
				Action done = _gone;
				_gone = null;
				SetProcess(false);
				done?.Invoke();
			}

			return;
		}

		if (_wait is not double wait)
			return;

		_wait = wait - delta;
		if (_wait > 0)
			return;

		_wait = null;
		_appearance.Show();
	}

	// Unseen, until PopIn or ShowAtOnce.
	public void Conceal()
	{
		_wait = null;
		_appearance.Snap(false);
		// Still laid out, only see-through: hidden text would not know its height.
		_content.Visible = true;
	}

	public void PopIn(double delay)
	{
		Conceal();
		_wait = delay;
	}

	public void ShowAtOnce()
	{
		_wait = null;
		_appearance.Snap(true);
	}
}
