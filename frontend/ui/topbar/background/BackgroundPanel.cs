using System;
using Godot;

// The settings of the Background, in a floating panel like a widget's Properties.
// They are not widget changes, so they are not in the edit history.
public partial class BackgroundPanel : FloatingPanel
{
	// As a widget's single page: as high as its settings need.
	private static readonly Vector2 SmallestSize = new(340, 160);

	private readonly ConfigPage _page;

	// Godot needs a constructor without parameters.
	public BackgroundPanel() { }

	public BackgroundPanel(Background background, Func<Rect2> freeArea)
		: base("Background", () => true, freeArea)
	{
		// Its colour's alpha is how strongly the glass is tinted.
		ThemeTypeVariation = "FrostedPanel";
		CustomMinimumSize = SmallestSize;
		Rows.AddChild(new HSeparator());

		var tab = new ConfigTab("Background", [new ConfigGroup(null, Settings(background))]);
		// There is no text area among them to be told about.
		_page = new ConfigPage(tab, _ => { }) { Visible = true };
		Rows.AddChild(_page);
		// Space below the list, as in a widget's menu.
		Rows.AddChild(new Control { CustomMinimumSize = new Vector2(0, Padding / 2) });
	}

	public override void _Ready()
	{
		base._Ready();
		Frost.Apply(this);
	}

	// Builds the settings first, which pop in along with us.
	protected override async void Open()
	{
		if (!await Prepare(SmallestSize, _page))
			return;

		base.Open();
		PopInSequence.Play(_page);
	}

	public override void _Process(double delta)
	{
		FitHeight(_page, SmallestSize);
		base._Process(delta);
	}

	// Top left of the free area, below the top bar and its button.
	protected override void Place()
	{
		Position = FreeArea().Position + new Vector2(Padding, Padding);
	}

	private static WidgetProperty[] Settings(Background background)
	{
		var defaults = new BackgroundConfig();

		return [
			new ToggleProperty("Transparent",
				() => background.Transparent, on => background.Transparent = on, defaults.Transparent)
			{
				Tooltip = "Removes the overlay's background, so you see what is behind the window.",
			},
			new ToggleProperty("Clear when unfocused",
				() => background.ClearWhenUnfocused, on => background.ClearWhenUnfocused = on,
				defaults.ClearWhenUnfocused)
			{
				Tooltip = "Clears the background, grid included, while another program has focus.",
			},
			new NumberProperty("Fade out delay", 0, 5, 0.1,
				() => background.FadeDelay,
				(value, _) => background.FadeDelay = (float)value,
				defaults.FadeDelay,
				value => background.FadeDelay = (float)value)
			{
				Tooltip = "Seconds without focus before the background starts to fade out.",
			},
			new NumberProperty("Fade out time", 0, 5, 0.1,
				() => background.FadeOutTime,
				(value, _) => background.FadeOutTime = (float)value,
				defaults.FadeOutTime,
				value => background.FadeOutTime = (float)value)
			{
				Tooltip = "Seconds fading out takes. 0 clears at once.",
			},
			new NumberProperty("Fade in time", 0, 5, 0.1,
				() => background.FadeInTime,
				(value, _) => background.FadeInTime = (float)value,
				defaults.FadeInTime,
				value => background.FadeInTime = (float)value)
			{
				Tooltip = "Seconds the background takes to fade back in. 0 is at once.",
			},
			new NumberProperty("Grid size", 10, 200, 1,
				() => background.GridSize,
				(value, _) => background.GridSize = (int)value,
				defaults.GridSize,
				value => background.GridSize = (int)value)
			{
				Tooltip = "The size of the checkerboard's squares.",
			},
			new NumberProperty("Grid transparency", 0, 1, 0.01,
				() => background.GridTransparency,
				(value, _) => background.GridTransparency = (float)value,
				defaults.GridTransparency,
				value => background.GridTransparency = (float)value)
			{
				Tooltip = "How see-through the checkerboard is. 1 hides it.",
			},
			new ColorProperty("Grid color 1",
				() => background.GridColor1, color => background.GridColor1 = color,
				color => background.GridColor1 = color, defaults.GridColor1)
			{
				Tooltip = "One of the checkerboard's two colours.",
			},
			new ColorProperty("Grid color 2",
				() => background.GridColor2, color => background.GridColor2 = color,
				color => background.GridColor2 = color, defaults.GridColor2)
			{
				Tooltip = "One of the checkerboard's two colours.",
			},
			new ButtonProperty("Match color 2 to color 1",
				() => background.GridColor2 = background.GridColor1)
			{
				Tooltip = "Gives both squares the same colour.",
			},
		];
	}
}
