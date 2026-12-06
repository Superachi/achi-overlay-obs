using System;
using Godot;

// A box to type a number in, kept between a minimum and a maximum.
// Enter or clicking elsewhere applies it, Escape brings the old value back.
// Built on Godot's SpinBox, which does the parsing and clamping.
// It can have a slider, which previews while dragged and applies on release.
public partial class NumberField : HBoxContainer
{
	// It stretches over what its row has left.
	private const float SmallestSliderWidth = 140;

	private readonly SpinBox _box = new();
	private readonly Func<double> _get;
	// The text as it was before typing started.
	private string _before = "";
	// The second value is true for changes that belong to one run of scrolling.
	private readonly Action<double, bool> _set;
	private bool _scrolling;
	// While the range is being changed, which the box answers by clamping its value.
	private bool _changingRange;
	// Null without a slider.
	private readonly Action<double> _preview;
	private HSlider _slider;
	private bool _sliding;
	// The value when the slider was grabbed.
	private double _slideStart;

	// If given, asked every frame for the largest value, which the box and slider follow.
	public Func<double> CurrentMax { get; init; }

	// The same for the smallest value.
	public Func<double> CurrentMin { get; init; }

	// Godot needs a constructor without parameters.
	public NumberField() { }

	// get is asked for the value to show, set is given what was typed. With a
	// reset value, a button before the box sets that. Giving preview adds a
	// slider: preview shows a value without recording it.
	public NumberField(double min, double max, double step,
		Func<double> get, Action<double, bool> set, double? reset = null,
		Action<double> preview = null, bool resetSpace = true)
	{
		_get = get;
		_set = set;
		_preview = preview;
		_box.MinValue = min;
		_box.MaxValue = max;
		_box.Step = step;
		_box.SetValueNoSignal(get());
		_box.ValueChanged += OnValueChanged;

		if (reset is double value)
			FieldStart.AddTo(this, () => set(value, false), $"Reset to {value:0.####}");
		else
			FieldStart.AddTo(this, resetSpace: resetSpace);

		AddChild(_box);

		if (preview is not null)
			AddSlider();
	}

	private LineEdit Text => _box.GetLineEdit();

	public override void _Ready()
	{
		Text.FocusEntered += () => _before = Text.Text;
		Text.TextSubmitted += _ => Text.ReleaseFocus();
		Text.GuiInput += OnTextInput;
	}

	// Clicking something that can't take the focus has to end the typing too.
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton { Pressed: true } click && Text.HasFocus()
			&& !_box.GetGlobalRect().HasPoint(click.Position))
		{
			_box.Apply();
			Text.ReleaseFocus();
		}
	}

	// Follows changes made elsewhere, such as an undo, but not while typing.
	public override void _Process(double delta)
	{
		if (CurrentMax is not null && CurrentMax() != _box.MaxValue)
		{
			// The box clamps its value to the new range and says so: that isn't a change
			// of the user's, so it isn't recorded. The setting itself is left alone.
			_changingRange = true;
			_box.MaxValue = CurrentMax();
			_changingRange = false;
		}

		if (CurrentMin is not null && CurrentMin() != _box.MinValue)
		{
			_changingRange = true;
			_box.MinValue = CurrentMin();
			_changingRange = false;
		}

		if (Text.HasFocus() || _sliding)
			return;

		_box.SetValueNoSignal(_get());
		// It shares the value, but isn't told to draw it again.
		_slider?.QueueRedraw();
	}

	private void AddSlider()
	{
		_slider = new HSlider
		{
			CustomMinimumSize = new Vector2(SmallestSliderWidth, 0),
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
			SizeFlagsVertical = SizeFlags.ShrinkCenter,
			// No keys. The wheel is ours: Godot's would follow the curved track.
			FocusMode = FocusModeEnum.None,
			Scrollable = false
		};
		// One value and range for both, so they always agree.
		_box.Share(_slider);
		// Finer at the low end. Only works for ranges above 0.
		_slider.ExpEdit = _box.MinValue > 0;

		_slider.DragStarted += () =>
		{
			_sliding = true;
			_slideStart = _get();
		};
		_slider.DragEnded += _ => EndSlide();
		_slider.GuiInput += OnSliderScroll;
		AddChild(_slider);
	}

	// One step per notch, as the box does.
	private void OnSliderScroll(InputEvent @event)
	{
		if (_sliding || @event is not InputEventMouseButton { Pressed: true } click)
			return;

		// The wheel only changes the value after the box was clicked into. Left
		// alone, it goes on to scroll the list.
		if (!Text.HasFocus())
			return;

		double step;
		if (click.ButtonIndex == MouseButton.WheelUp)
			step = _box.Step;
		else if (click.ButtonIndex == MouseButton.WheelDown)
			step = -_box.Step;
		else
			return;

		_scrolling = true;
		_box.Value += step;
		_scrolling = false;
		_slider.AcceptEvent();
	}

	private void OnValueChanged(double value)
	{
		if (_changingRange)
			return;

		if (_sliding)
			_preview(value);
		else
			_set(value, _scrolling);
	}

	// The whole drag becomes one change: back to the start, then set the result.
	private void EndSlide()
	{
		_sliding = false;
		double result = _box.Value;
		_preview(_slideStart);
		_set(result, false);
	}

	private void OnTextInput(InputEvent @event)
	{
		if (!@event.IsActionPressed("ui_cancel"))
			return;

		// Put back by hand: the SpinBox only rewrites it when the value changes,
		// and would apply the typed text on losing the focus.
		Text.Text = _before;
		Text.ReleaseFocus();
		Text.AcceptEvent();
	}
}
