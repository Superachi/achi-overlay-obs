using Godot;

// A plain box to try out Motion on: Preview enter and Preview exit in its menu.
// It shows how a widget uses MotionPlayer: the box is a child of Content, which the
// widget leaves alone.
public partial class MotionTestWidget : BoxWidget
{
	private readonly Panel _box = new() { ThemeTypeVariation = "SpacePanel" };
	private readonly MotionPlayer _player;
	private Tween _reappear;

	public const string TypeId = "test_motion";
	protected override string Type => TypeId;

	public Motion Enter { get; } = new("enter");
	public Motion Exit { get; } = new("exit");

	public MotionTestWidget() : base(300, 200)
	{
		_player = new MotionPlayer(_box);
	}

	public override void _Ready()
	{
		Content.AddChild(_box);
		Content.AddChild(_player);
		_player.Finished += OnFinished;
		OnResized();
	}

	protected override void OnResized()
	{
		_box.Size = Size;
	}

	public override ConfigTab[] ConfigTabs(WidgetActions actions)
	{
		return [
			new ConfigTab("Enter", [new ConfigGroup(null, [
				new ButtonProperty("Preview enter", PreviewEnter)
				{
					Tooltip = "Plays how the box comes in.",
				},
				.. MotionRows.Create(this, actions, Enter, "Slide from"),
			])], "How the box comes in"),
			new ConfigTab("Exit", [new ConfigGroup(null, [
				new ButtonProperty("Preview exit", PreviewExit)
				{
					Tooltip = "Plays how the box leaves, then brings it back.",
				},
				.. MotionRows.Create(this, actions, Exit, "Slide to"),
			])], "How the box leaves"),
			new ConfigTab("Widget", [new ConfigGroup(null, Properties(actions))], "The box itself"),
		];
	}

	public override void Load(ConfigFile file)
	{
		base.Load(file);
		Enter.Load(file, Name);
		Exit.Load(file, Name);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);
		Enter.Save(file, Name);
		Exit.Save(file, Name);
	}

	private void PreviewEnter()
	{
		_reappear?.Kill();
		_player.Snap(false);
		_player.Play(Enter, true);
	}

	private void PreviewExit()
	{
		_reappear?.Kill();
		_player.Snap(true);
		_player.Play(Exit, false);
	}

	// After leaving, the box comes back a moment later, to try again.
	private void OnFinished(bool entered)
	{
		if (entered)
			return;

		_reappear?.Kill();
		_reappear = CreateTween();
		_reappear.TweenInterval(0.6);
		_reappear.TweenCallback(Callable.From(() => _player.Snap(true)));
	}
}
