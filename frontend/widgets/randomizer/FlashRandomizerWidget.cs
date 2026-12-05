using Godot;

// The word flash randomizer: your words flash past one at a time until one stays.
// Spec: https://github.com/Superachi/achi-overlay-obs/issues/15
public partial class FlashRandomizerWidget : RandomizerWidget
{
	public Motion WordEnter { get; } = new("word_enter");
	public Motion WordExit { get; } = new("word_exit");

	// Whether moving words are cut off at the box's edges.
	public bool ClipWords { get; set; } = true;

	// The name from before there were more kinds, so saved layouts load.
	public const string TypeId = "randomizer";
	protected override string Type => TypeId;

	public FlashRandomizerWidget() : base(600, 200) { }

	public override void Load(ConfigFile file)
	{
		base.Load(file);

		string section = Name;
		WordEnter.Load(file, section);
		WordExit.Load(file, section);
		ClipWords = file.GetValue(section, "clip_words", ClipWords).AsBool();
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);

		string section = Name;
		WordEnter.Save(file, section);
		WordExit.Save(file, section);
		file.SetValue(section, "clip_words", ClipWords);
	}

	protected override SpinStyle CreateSpin() => new FlipStyle(Style, WordEnter, WordExit);

	protected override void PrepareSpin(SpinStyle spin)
	{
		// Only what moves needs cutting off: long words show whole otherwise.
		spin.ClipPassing = ClipWords && (WordEnter.HasEffect || WordExit.HasEffect);
	}

	protected override WidgetProperty[] MotionToggles(WidgetActions actions)
	{
		return [
			new ToggleProperty("Cut off at the box", () => ClipWords,
				on => actions.SetSetting(this, this, PropertyName.ClipWords, on), true)
			{
				Tooltip = "Hides passing words outside the widget's box, when a word motion is set. " +
					"The winner is never cut off.",
			},
		];
	}

	protected override ConfigGroup[] WordMotionGroups(WidgetActions actions)
	{
		const string shortened = " Shortened while words pass faster than that.";

		return [
			MotionGroup(actions, "Word enter", WordEnter, "Slide from", shortened),
			MotionGroup(actions, "Word leave", WordExit, "Slide to", shortened),
		];
	}
}
