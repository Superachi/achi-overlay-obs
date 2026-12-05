using System;
using Godot;

// The word reel randomizer: several words roll past and slow to a stop with the winner
// in the middle.
// Spec: https://github.com/Superachi/achi-overlay-obs/issues/25
public partial class ReelRandomizerWidget : RandomizerWidget
{
	private int _wordsShown = ReelStyle.DefaultShown;
	private int _direction = ReelStyle.Down;
	private int _tickStagger;

	public int WordsShown
	{
		get => _wordsShown;
		set => _wordsShown = Math.Clamp(value, ReelStyle.MinShown, ReelStyle.MaxShown);
	}

	// Which way the words roll, see ReelStyle.
	public int Direction
	{
		get => _direction;
		set => _direction = Math.Clamp(value, ReelStyle.Down, ReelStyle.Right);
	}

	// Frames the reel holds at each tick, 0 for none.
	public int TickStagger
	{
		get => _tickStagger;
		set => _tickStagger = Math.Clamp(value, 0, ReelStyle.MaxStagger);
	}

	protected override string Type => "reel_randomizer";

	public ReelRandomizerWidget() : base(600, 400) { }

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		WordsShown = file.GetValue(section, "reel_words", WordsShown).AsInt32();
		Direction = file.GetValue(section, "reel_direction", Direction).AsInt32();
		TickStagger = file.GetValue(section, "reel_stagger", TickStagger).AsInt32();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		file.SetValue(section, "reel_words", WordsShown);
		file.SetValue(section, "reel_direction", Direction);
		file.SetValue(section, "reel_stagger", TickStagger);
	}

	protected override SpinStyle CreateSpin() => new ReelStyle(Style);

	protected override void UpdateSpin(SpinStyle spin)
	{
		var reel = (ReelStyle)spin;
		reel.Shown = WordsShown;
		reel.Direction = Direction;
		reel.Stagger = TickStagger;
	}

	protected override WidgetProperty[] SpinRows(WidgetActions actions)
	{
		return [
			new NumberProperty("Words shown", ReelStyle.MinShown, ReelStyle.MaxShown, 1,
				() => WordsShown,
				(value, scrolled) => actions.SetSetting(this, this, PropertyName.WordsShown,
					(int)value, scrolled),
				Reset: ReelStyle.DefaultShown, Preview: value => WordsShown = (int)value)
			{
				Tooltip = "How many words are on the reel at once.",
			},
			new ChoiceProperty("Direction", ["Down", "Up", "Left", "Right"], () => Direction,
				choice => actions.SetSetting(this, this, PropertyName.Direction, choice),
				Reset: ReelStyle.Down)
			{
				Tooltip = "Which way the words roll. For Left and Right, a wide box keeps them apart.",
			},
			new NumberProperty("Tick stagger", 0, ReelStyle.MaxStagger, 1,
				() => TickStagger,
				(value, scrolled) => actions.SetSetting(this, this, PropertyName.TickStagger,
					(int)value, scrolled),
				Reset: 0, Preview: value => TickStagger = (int)value)
			{
				Tooltip = "Frames (at 60 a second) the reel catches at each tick, like a "
					+ "physical wheel. 0 rolls smoothly.",
			},
		];
	}
}
