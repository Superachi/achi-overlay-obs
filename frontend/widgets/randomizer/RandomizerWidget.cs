using System;
using System.Collections.Generic;
using Godot;

// Base of the word randomizers: click one and your words pass until one stays. Each
// kind brings a SpinStyle, which is how the words pass.
// Specs: https://github.com/Superachi/achi-overlay-obs/issues/15 and /25
public abstract partial class RandomizerWidget : BoxWidget
{
	private const string DefaultWords = "Pizza\nTacos\nSushi\nBurgers";

	private readonly RandomizerPool _pool = new();
	private readonly RectangleStyle _boxStyle = DefaultBox();
	private readonly Surface _box;
	private readonly SpinStyle _spin;
	// Shown before the first spin and without words.
	private readonly CenteredText _hint;
	private readonly MovingText _winner;
	private float _duration = DefaultDuration;
	private float _startRate = DefaultStartRate;
	private float _durationVariation;
	// The word being spun towards, or null while not spinning.
	private string _target;

	public const float MinDuration = 0.5f;
	public const float MaxDuration = 20;
	public const float DefaultDuration = 3;
	public const float MaxDurationVariation = 5;
	public const float MinStartRate = 2;
	public const float MaxStartRate = 40;
	public const float DefaultStartRate = 15;

	// Clicked outside edit mode, as the sound button is.
	protected override bool TakesMouse => true;

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	// The text has its own.
	public override bool HasTransparency => false;

	public TextStyle Style { get; } = new();

	// One word or phrase per line.
	public string Words { get; set; } = DefaultWords;

	// Whether a winner is left out of later spins.
	public bool RemoveWinner { get; set; }

	// Whether the box behind the words is drawn.
	public bool ShowBox { get; set; } = true;

	// Seconds a spin takes.
	public float Duration
	{
		get => _duration;
		set => _duration = Mathf.Clamp(value, MinDuration, MaxDuration);
	}

	// Each spin adds a random number of seconds from minus to plus this to the duration.
	public float DurationVariation
	{
		get => _durationVariation;
		set => _durationVariation = Mathf.Clamp(value, 0, MaxDurationVariation);
	}

	// Words a second at the start of a spin.
	public float StartRate
	{
		get => _startRate;
		set => _startRate = Mathf.Clamp(value, MinStartRate, MaxStartRate);
	}

	protected RandomizerWidget(float width, float height) : base(width, height)
	{
		_box = new Surface(_boxStyle);
		_spin = CreateSpin();
		_spin.WordShown += PlayTick;
		_hint = new CenteredText(Style);
		_winner = new MovingText(WinnerStyle, Letters);
		// Still until a spin settles, also after a restart.
		StopHighlight();
	}

	public override void _Ready()
	{
		Fill(_box);
		Fill(_hint);
		Fill(_spin);
		Fill(_winner);

		// On top, to take the clicks.
		var clicks = new Control { MouseDefaultCursorShape = CursorShape.PointingHand };
		clicks.GuiInput += input =>
		{
			if (input is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
				Spin();
		};
		Fill(clicks);
		ShowWords();
	}

	// Also follows settings changed by the menu, undo and redo.
	public override void _Process(double delta)
	{
		UpdateSpin(_spin);
		if (_target != null && _spin.Advance(delta))
			Settle();
		else
			TimeHighlight(delta);

		ShowWords();
	}

	// How this kind's spin looks. Called by the constructor: only use what is set before
	// it runs, such as fields with initializers.
	protected abstract SpinStyle CreateSpin();

	// Hands the style this kind's settings, as a spin is about to start.
	protected virtual void PrepareSpin(SpinStyle spin) { }

	// The same for settings the style also follows during a spin, every frame.
	protected virtual void UpdateSpin(SpinStyle spin) { }

	// A new widget's box: see-through black with round corners. Also what reset gives.
	private static RectangleStyle DefaultBox() =>
		new(new SurfaceStyle { Color = Colors.Black, StartTransparency = 0.7f, Radius = 15 });

	private void Fill(Control control)
	{
		Content.AddChild(control);
		control.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}

	private void Settle()
	{
		_pool.Won(_target, RemoveWinner);
		_target = null;
		ShowWords();
		_winner.Enter(WinnerEnter);
		StartHighlight();
		PlayResult();
		SaveToState();
	}

	private void PutWordsBack()
	{
		_pool.PutBack();
		SaveToState();
	}

	// One of the three at a time: the spin, a hint or the last winner.
	private void ShowWords()
	{
		bool spinning = _target != null;
		bool empty = RandomizerPool.Parse(Words).Count == 0;
		bool hint = !spinning && (empty || _pool.Winner == "");

		_box.Visible = ShowBox;
		_spin.Visible = spinning || _spin.Lingers;
		_hint.Visible = hint;
		_winner.Visible = !spinning && !hint;
		_hint.Value = empty ? "Add words in Properties" : "Click to spin";
		_winner.Value = _pool.Winner;
	}

	// Starts a spin, or starts one that is going over again, with a new pick.
	public void Spin()
	{
		List<string> words = _pool.Draw(Words, RemoveWinner);
		if (words.Count == 0)
			return;

		// Picked here, so every style has the same odds.
		_target = words[(int)(GD.Randi() % words.Count)];
		float duration = Duration + (float)GD.RandRange(-DurationVariation, DurationVariation);
		PrepareSpin(_spin);
		UpdateSpin(_spin);
		_spin.Start(words, _target, Mathf.Clamp(duration, MinDuration, MaxDuration), StartRate);
		StopHighlight();
		// Putting all words back is kept too.
		SaveToState();
		ShowWords();
	}

	public override void LoadState(ConfigFile file)
	{
		_pool.Load(file, Name);
	}

	public override void SaveState(ConfigFile file)
	{
		_pool.Save(file, Name);
	}
}
