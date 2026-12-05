using Godot;

// The winner of a word randomizer: its own look, and the animation that highlights it.
public partial class RandomizerWidget
{
	// The values of HighlightEnds.
	public const int OnNextClick = 0;
	public const int AfterTime = 1;

	public const float MinHighlightTime = 0.5f;
	public const float MaxHighlightTime = 300;
	public const float DefaultHighlightTime = 5;

	private float _highlightTime = DefaultHighlightTime;
	// Seconds the current highlight has lasted.
	private double _highlighted;
	// Whether a spin's winner is being highlighted, so its time can run out.
	private bool _highlighting;

	public TextStyle WinnerStyle { get; } = new();

	public TextAnimation Letters { get; } = DefaultLetters();

	public int HighlightEnds { get; set; }

	// Seconds, for AfterTime.
	public float HighlightTime
	{
		get => _highlightTime;
		set => _highlightTime = Mathf.Clamp(value, MinHighlightTime, MaxHighlightTime);
	}

	// A new widget's animation. Also what reset gives.
	private static TextAnimation DefaultLetters() =>
		new() { Wiggle = true, Bulge = true, BulgeAmount = 0.15f, ColourShift = true };

	private void StartHighlight()
	{
		_highlighted = 0;
		_highlighting = true;
		_winner.Label.Animate = true;
		_winner.Label.RestartAnimation();
	}

	private void StopHighlight()
	{
		_highlighting = false;
		_winner.Label.Animate = false;
	}

	private void TimeHighlight(double delta)
	{
		_highlighted += delta;
		if (!_highlighting || HighlightEnds != AfterTime || _highlighted < HighlightTime)
			return;

		if (!WinnerExit.HasEffect)
		{
			StopHighlight();
			return;
		}

		// It goes as it is, still animated, and stays away until the next spin.
		_highlighting = false;
		_winner.Leave(WinnerExit);
	}

	private ConfigTab WinnerTab(WidgetActions actions)
	{
		return new ConfigTab("Winner", [
			new ConfigGroup(null, [
				TestSpinButton(),
				new ChoiceProperty("Highlight ends", ["On next click", "After a time"],
					() => HighlightEnds,
					choice => actions.SetSetting(this, this, PropertyName.HighlightEnds, choice),
					Reset: OnNextClick)
				{
					Tooltip = "When the highlight is over. The winner then leaves with the Winner leave " +
						"motion, or without one stays, no longer animated.",
				},
				Number(actions, "Highlight time", "How many seconds the winner is highlighted.",
					PropertyName.HighlightTime, MinHighlightTime, MaxHighlightTime, 0.5,
					DefaultHighlightTime) with
				{
					Shown = () => HighlightEnds == AfterTime,
				},
			]),
			new ConfigGroup("Style", [
				new ButtonProperty("Copy from Text",
					() => actions.SetSettings(this, WinnerStyle, Style.Values()))
				{
					Tooltip = "Gives the winner the same look as the Text tab. They are not linked after.",
				},
				.. StyleRows(actions, WinnerStyle),
			]),
			.. TextAnimationRows.Create(this, actions, Letters, DefaultLetters()),
		], "How the winner looks and moves");
	}

	private void LoadWinner(ConfigFile file, string section)
	{
		WinnerStyle.Load(file, section, "winner");
		Letters.Load(file, section);
		HighlightEnds = Mathf.Clamp(file.GetValue(section, "highlight_ends", HighlightEnds).AsInt32(),
			OnNextClick, AfterTime);
		HighlightTime = file.GetValue(section, "highlight_time", HighlightTime).AsSingle();
	}

	private void SaveWinner(ConfigFile file, string section)
	{
		WinnerStyle.Save(file, section, "winner");
		Letters.Save(file, section);
		file.SetValue(section, "highlight_ends", HighlightEnds);
		file.SetValue(section, "highlight_time", HighlightTime);
	}
}
