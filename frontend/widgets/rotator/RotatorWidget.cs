using System;
using System.Collections.Generic;
using Godot;

// Shows part of a list of words and slides the list on by one word every few seconds,
// round to the top again at the end. A click goes one word on, a right-click one back.
// Spec: https://github.com/Superachi/achi-overlay-obs/issues/97
public partial class RotatorWidget : BoxWidget
{
	public const string TypeId = "word_rotator";

	private const string DefaultWords = "Player 1\nPlayer 2\nPlayer 3\nPlayer 4\nPlayer 5\nPlayer 6";
	public const float MinPause = 0.5f;
	public const float MaxPause = 60;
	public const float DefaultPause = 3;
	public const float MinSlide = 0.1f;
	public const float MaxSlide = 5;
	public const float DefaultSlide = 0.6f;

	private static readonly Logger _log = Log.For("Rotator");

	private readonly RectangleStyle _boxStyle = DefaultBox();
	private readonly Surface _box;
	private readonly WordStrip _strip;
	private readonly CenteredText _hint;
	private readonly Control _clicks;
	private bool _wasRotating = true;
	private bool _wasClicking = true;
	private List<string> _list = [];
	private string _listText;
	private int _shown = 5;
	private int _direction = WordStrip.Up;
	private float _pause = DefaultPause;
	private float _slide = DefaultSlide;
	// The slide in progress: from where, to which whole position, and how far along (0-1).
	private double _from;
	private double _to;
	private double _progress = 1;
	// Seconds until the next automatic step.
	private double _wait = DefaultPause;

	// Clicked outside edit mode, as the randomizer is.
	protected override bool TakesMouse => true;

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	// The text has its own.
	public override bool HasTransparency => false;

	public TextStyle Style { get; } = new();

	public SoundSettings Tick { get; } = new("tick_sound");

	// One word or phrase per line.
	public string Words { get; set; } = DefaultWords;

	// Whether the box behind the words is drawn.
	public bool ShowBox { get; set; } = true;

	// Whether the list moves on by itself.
	public bool Rotating { get; set; } = true;

	// Whether a click goes a word on and a right-click a word back.
	public bool ClickToStep { get; set; } = true;

	public int WordsShown
	{
		get => _shown;
		set => _shown = Math.Clamp(value, WordStrip.MinShown, WordStrip.MaxShown);
	}

	// Which way the words move, see WordStrip.
	public int Direction
	{
		get => _direction;
		set => _direction = Math.Clamp(value, WordStrip.Up, WordStrip.Right);
	}

	// Seconds a position stays before the list moves on.
	public float Pause
	{
		get => _pause;
		set => _pause = Mathf.Clamp(value, MinPause, MaxPause);
	}

	// Seconds one step takes.
	public float SlideTime
	{
		get => _slide;
		set => _slide = Mathf.Clamp(value, MinSlide, MaxSlide);
	}

	public RotatorWidget() : base(300, 400)
	{
		_box = new Surface(_boxStyle);
		_strip = new WordStrip(Style);
		_hint = new CenteredText(Style) { Value = "Add words in Properties" };
		_clicks = new Control { MouseDefaultCursorShape = CursorShape.PointingHand };
	}

	protected override string Type => TypeId;

	public override void _Ready()
	{
		Fill(_box);
		Fill(_strip);
		Fill(_hint);

		// On top, to take the clicks.
		_clicks.GuiInput += OnClick;
		Fill(_clicks);
		Refresh();
	}

	public override void _Process(double delta)
	{
		Refresh();
		// Not drawn: nothing moves and nothing sounds.
		if (!IsDrawn)
			return;

		if (_list.Count <= WordsShown)
		{
			_from = _to = 0;
			_progress = 1;
		}
		else
		{
			if (_progress < 1)
				_progress = Math.Min(1, _progress + delta / SlideTime);
			else if (Rotating && (_wait -= delta) <= 0)
				Step(1);
		}

		_strip.Place(_list, ListPosition());
	}

	// One word on, or back with -1. Starts the pause over.
	public void Step(int by)
	{
		if (!IsDrawn || _list.Count <= WordsShown)
			return;

		_from = ListPosition();
		_to += by;
		_progress = 0;
		_wait = Pause;
		Sounds.Play(Tick);

		_log.Debug("Rotator {Widget} stepped by {By}", Name, by);
	}

	// Where the list is now: the slide eased between whole positions.
	private double ListPosition()
	{
		double eased = _progress * _progress * (3 - 2 * _progress);
		return _from + (_to - _from) * eased;
	}

	private void OnClick(InputEvent input)
	{
		if (!ClickToStep || input is not InputEventMouseButton { Pressed: true } click)
			return;

		if (click.ButtonIndex == MouseButton.Left)
			Step(1);
		else if (click.ButtonIndex == MouseButton.Right)
			Step(-1);
	}

	// Follows settings changed by the menu, undo and redo.
	private void Refresh()
	{
		if (_listText != Words)
		{
			_listText = Words;
			_list = RandomizerPool.Parse(Words);
			if (_list.Count == 0)
				_log.Warning("Rotator {Widget} has no words", Name);
			else
				_log.Debug("Rotator {Widget} has {Words} words, {Shown} shown", Name, _list.Count,
					WordsShown);
		}

		if (_wasRotating != Rotating || _wasClicking != ClickToStep)
		{
			_log.Info("Rotator {Widget}: rotating {Rotating}, click to step {Click}", Name, Rotating,
				ClickToStep);
			_wasRotating = Rotating;
			_wasClicking = ClickToStep;
		}

		_strip.Shown = WordsShown;
		_strip.Direction = Direction;
		_box.Visible = ShowBox;
		_hint.Visible = _list.Count == 0 && EditMode.Editing;
		_clicks.MouseFilter = ClickToStep ? Control.MouseFilterEnum.Stop : Control.MouseFilterEnum.Ignore;
	}

	// A new widget's box: see-through black with round corners. Also what reset gives.
	private static RectangleStyle DefaultBox() =>
		new(new SurfaceStyle { Color = Colors.Black, StartTransparency = 0.7f, Radius = 15 });

	private void Fill(Control control)
	{
		Content.AddChild(control);
		control.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}
}
