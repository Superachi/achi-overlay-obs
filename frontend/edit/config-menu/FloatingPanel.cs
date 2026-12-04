using System;
using System.Linq;
using Godot;

// A box on the screen that belongs to a widget, with a title bar to drag it by and
// a close button. It fades and grows in and out, like our menus.
public abstract partial class FloatingPanel : PanelContainer
{
	protected const int Padding = 8;
	private const string Group = "floating_panels";
	private readonly Func<bool> _stillWanted;
	private readonly Transition _transition;
	private HBoxContainer _header;
	private Label _title;
	// From the mouse to our top-left corner while being dragged, or else null.
	private Vector2? _grabOffset;

	// Subclasses add their content below the title bar.
	protected VBoxContainer Rows { get; } = new();
	protected Func<Rect2> FreeArea { get; }

	// Godot needs a constructor without parameters.
	protected FloatingPanel() { }

	// The panel closes once stillWanted returns false.
	protected FloatingPanel(string title, Func<bool> stillWanted, Func<Rect2> freeArea)
	{
		AddToGroup(Group);
		FreeArea = freeArea;
		_stillWanted = stillWanted;
		_transition = Transition.Attach(this, TransitionStyle.Pop);
		_transition.Hidden += QueueFree;
		// Looks defined in theme.tres.
		ThemeTypeVariation = "ModalPanel";

		_header = CreateHeader(title);
		Rows.AddChild(_header);

		var margin = new MarginContainer();
		foreach (string side in new[] { "left", "top", "right", "bottom" })
			margin.AddThemeConstantOverride($"margin_{side}", Padding);

		margin.AddChild(Rows);
		AddChild(margin);
	}

	// Placed once, so it doesn't move away from the mouse while scaling.
	public override void _Ready()
	{
		FitHeaderToTextBox();
		Place();
		_transition.Show();
	}

	public override void _Process(double delta)
	{
		if (!_stillWanted())
			Close();

		// The top bar may have been dragged to the other edge.
		KeepInFreeArea();
	}

	// What the controls on the title bar leave arrives here.
	public override void _GuiInput(InputEvent @event)
	{
		if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left } click)
		{
			// The title bar includes the space above it.
			bool onTitle = click.Position.Y <= Padding + _header.Size.Y;
			_grabOffset = click.Pressed && onTitle ? Position - click.GlobalPosition : null;
		}
		else if (@event is InputEventMouseMotion motion && _grabOffset is Vector2 offset)
		{
			// A release we never got, such as after another program took over.
			if (!motion.ButtonMask.HasFlag(MouseButtonMask.Left))
			{
				_grabOffset = null;
				return;
			}

			Position = motion.GlobalPosition + offset;
			KeepInFreeArea();
		}
	}

	// Whether any panel is at that point of the screen.
	public static bool Covers(SceneTree tree, Vector2 point)
	{
		return tree.GetNodesInGroup(Group).OfType<FloatingPanel>()
			.Any(panel => panel.GetGlobalRect().HasPoint(point));
	}

	// Fades out first, and removes itself when it is gone.
	public void Close()
	{
		_transition.Hide();
	}

	// Where the panel opens. Sets Position, and PivotOffset to grow from.
	protected abstract void Place();

	protected void KeepInFreeArea()
	{
		Rect2 free = FreeArea();
		Position = Position.Clamp(free.Position, (free.End - Size).Max(free.Position)).Round();
	}

	// Makes us as high as what is around the page plus all of its content, as far
	// as the screen allows. Call every frame: heights are only known after layout.
	protected void FitHeight(SmoothScroll page, Vector2 smallest)
	{
		float content = page.GetChild<Control>(0).GetCombinedMinimumSize().Y;
		float height = Mathf.Min(Size.Y - page.Size.Y + content, FreeArea().Size.Y);

		CustomMinimumSize = new Vector2(smallest.X, Mathf.Max(height, smallest.Y));
		Size = CustomMinimumSize;
	}

	// Adds a button left of the close button. While it is on, the replacement is
	// shown in the title's place. onSwapped is told after each change.
	protected ToggleButton AddTitleSwap(MenuEntry entry, Control replacement, Action<bool> onSwapped)
	{
		replacement.Visible = false;
		replacement.SizeFlagsHorizontal = SizeFlags.ExpandFill;
		_header.AddChild(replacement);
		_header.MoveChild(replacement, _title.GetIndex() + 1);

		var button = new ToggleButton(entry, on =>
		{
			_title.Visible = !on;
			replacement.Visible = on;
			onSwapped(on);
		}, hasDot: false, button: new Button { ToggleMode = true });
		_header.AddChild(button);
		_header.MoveChild(button, replacement.GetIndex() + 1);
		return button;
	}

	// The title bar is always as high as with a box to type in, such as the search,
	// so swapping the title for one moves nothing.
	private void FitHeaderToTextBox()
	{
		// Only in the tree does a box know its height from the theme.
		var box = new LineEdit { ClearButtonEnabled = true };
		_header.AddChild(box);
		_header.CustomMinimumSize = new Vector2(0, box.GetCombinedMinimumSize().Y);
		_header.RemoveChild(box);
		box.QueueFree();
	}

	// A cog and the title on the left, and a close button on the right.
	private HBoxContainer CreateHeader(string title)
	{
		var header = new HBoxContainer { MouseDefaultCursorShape = CursorShape.Move };
		header.AddChild(new TextureRect
		{
			Texture = Icons.Load("gear"),
			StretchMode = TextureRect.StretchModeEnum.KeepCentered,
			// What is clicked here drags the panel, as on the rest of the bar.
			MouseFilter = MouseFilterEnum.Pass,
		});
		_title = new Label
		{
			Text = title,
			ThemeTypeVariation = "WindowTitle",
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
		};
		header.AddChild(_title);
		header.AddChild(new ActionButton(new MenuEntry("", Close,
			Tooltip: "Close", Icon: Icons.Load("xmark"))));
		return header;
	}
}
