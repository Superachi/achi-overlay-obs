using Godot;

// Base for everything on the overlay that can be moved, scaled and layered.
// The node's Name is the widget's id, and its section in the layout file.
// Subclasses override Load and Save for their own settings, and call base.
public abstract partial class OverlayWidget : Control
{
	// How much of a widget has to stay on the screen, whatever repositions it.
	public const float MinVisible = 20;
	// The limits of what edit mode can set.
	public const float MinScale = 0.2f;
	public const float MaxScale = 10;

	private bool _flipH;
	private bool _flipV;
	private float _transparency;
	private float _dim;

	// Written to the layout file, so we know which class to create when loading.
	// Each widget returns its own public TypeId constant, which other code uses to
	// name that kind. Its value is saved, so it must not change.
	protected abstract string Type { get; }

	// Whether what is drawn gets the mouse outside edit mode, as a button does.
	protected virtual bool TakesMouse => false;

	// What subclasses draw goes in here, not directly in the widget.
	protected Control Content { get; } = new() { MouseFilter = MouseFilterEnum.Ignore };

	protected OverlayWidget()
	{
		// Widgets let clicks through, unless a kind takes the mouse. So that nothing
		// drawn inside the others blocks it, Content sits in a layer without the mouse.
		// Not set on Content itself: its Transition sets that property.
		MouseFilter = MouseFilterEnum.Ignore;
		var inert = new Control
		{
			MouseFilter = MouseFilterEnum.Ignore,
			MouseBehaviorRecursive = TakesMouse
				? MouseBehaviorRecursiveEnum.Inherited
				: MouseBehaviorRecursiveEnum.Disabled
		};
		AddChild(inert);
		inert.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		inert.AddChild(Content);
		// Always as big as the widget, and grows from the middle.
		Content.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		Content.Resized += () => Content.PivotOffset = Content.Size / 2;

		_appearance = Transition.Attach(Content, TransitionStyle.Pop);
		_appearance.Snap(true);
	}

	// How far, in pixels, the selection outline sits outside the widget's real bounds, so
	// the edges of what is drawn stay visible. Clicks and bounds are unchanged.
	public virtual float SelectionPadding =>
		NineSliceGuides.ShownOn(this) ? NineSliceGuides.SelectionRoom : 0;

	// Whether edit mode has it selected, for a widget that shows helpers then.
	public bool IsSelected { get; set; }

	// Clicks in edit mode go through it, so only the widget list can select it. Anything
	// that picks a widget by where the mouse is has to skip it.
	public bool IsLocked { get; set; }

	// What flipping looks like is up to each kind, in ApplyFlip.
	public bool FlipH
	{
		get => _flipH;
		set { _flipH = value; ApplyFlip(); }
	}

	public bool FlipV
	{
		get => _flipV;
		set { _flipV = value; ApplyFlip(); }
	}

	// For both effects, 0 is unchanged. Transparency 1 is invisible.
	public float Transparency
	{
		get => _transparency;
		set
		{
			_transparency = Mathf.Clamp(value, 0, 1);
			ApplyEffects();
		}
	}

	// Dim 1 is pure black.
	public float Dim
	{
		get => _dim;
		set
		{
			_dim = Mathf.Clamp(value, 0, 1);
			ApplyEffects();
		}
	}

	// Kinds that can't be flipped a certain way leave the option out of their menu.
	public virtual bool CanFlipHorizontally => true;
	public virtual bool CanFlipVertically => true;

	// Kinds with transparency settings of their own do without the general one.
	public virtual bool HasTransparency => true;

	// The area the widget covers on the screen, which can be clicked in edit mode.
	public Rect2 Bounds => new(Position, Size * Scale);

	// The allowed position nearest to the wanted one. Give the scale or the
	// unscaled size if the widget is about to get a new one.
	public Vector2 KeepOnScreen(Vector2 position, float? scale = null, Vector2? newSize = null)
	{
		Vector2 size = (newSize ?? Size) * (scale ?? Scale.X);
		Vector2 lowest = Vector2.One * MinVisible - size;
		Vector2 highest = GetViewportRect().Size - Vector2.One * MinVisible;

		return position.Clamp(lowest, highest);
	}

	// Shows the current FlipH and FlipV. Can be called before _Ready.
	protected virtual void ApplyFlip() { }

	// Where the middle of the widget is in the middle of the screen, in whole pixels.
	public Vector2 CenteredPosition() => PositionAround(GetViewportRect().Size / 2);

	// Where the widget is centered sideways, keeping its height, in whole pixels.
	public Vector2 CenteredHorizontally()
	{
		Vector2 centred = CenteredPosition();
		return new Vector2(centred.X, Position.Y);
	}

	// Where the widget is centered up and down, keeping its sideways position.
	public Vector2 CenteredVertically()
	{
		Vector2 centred = CenteredPosition();
		return new Vector2(Position.X, centred.Y);
	}

	// Where the widget's box touches the screen's edge or corner, in whole pixels.
	// Direction: -1 is left or up, 1 is right or down, 0 keeps that axis as it is.
	public Vector2 AlignedToEdge(Vector2I direction)
	{
		Vector2 free = GetViewportRect().Size - Bounds.Size;
		float x = direction.X < 0 ? 0 : direction.X > 0 ? free.X : Position.X;
		float y = direction.Y < 0 ? 0 : direction.Y > 0 ? free.Y : Position.Y;
		return new Vector2(x, y).Round();
	}

	// Where the middle of the widget is at a point on screen, in whole pixels.
	public Vector2 PositionAround(Vector2 centre)
	{
		return KeepOnScreen(centre - Bounds.Size / 2).Round();
	}

	// The right-click menu in edit mode. Subclasses can add to base.Menu(actions),
	// or return a list of their own.
	public virtual MenuEntry[] Menu(WidgetActions actions) => actions.Defaults(this);

	// The settings in the Properties menu. Subclasses add to them as they do to Menu.
	public virtual WidgetProperty[] Properties(WidgetActions actions) => actions.DefaultProperties(this);

	// The pages of the Properties menu: by default one, with Properties.
	public virtual ConfigTab[] ConfigTabs(WidgetActions actions) =>
		[new ConfigTab("Properties", [new ConfigGroup(null, Properties(actions))])];

	// Values missing from the file keep what the widget already has.
	public virtual void Load(ConfigFile file)
	{
		string section = Name;

		Position = file.GetValue(section, "position", Position).AsVector2();
		ZIndex = file.GetValue(section, "layer", ZIndex).AsInt32();

		// One number, so a widget can't be stretched out of proportion.
		float scale = file.GetValue(section, "scale", Scale.X).AsSingle();
		Scale = new Vector2(scale, scale);

		FlipH = file.GetValue(section, "flip_h", FlipH).AsBool();
		FlipV = file.GetValue(section, "flip_v", FlipV).AsBool();
		if (HasTransparency)
			Transparency = file.GetValue(section, "transparency", Transparency).AsSingle();
		Dim = file.GetValue(section, "dim", Dim).AsSingle();
		Deleted = file.GetValue(section, "deleted", Deleted).AsBool();
		IsHidden = file.GetValue(section, "hidden", IsHidden).AsBool();
		IsLocked = file.GetValue(section, "locked", IsLocked).AsBool();
	}

	// Modulate covers all children, and the fade works on Content, so the two
	// don't overwrite each other.
	private void ApplyEffects()
	{
		float light = 1 - _dim;
		Modulate = new Color(light, light, light, 1 - _transparency);
	}

	// What happened while the overlay was used, rather than a setting: kept in the
	// state file, see WidgetState. A widget with such data overrides both, and calls
	// SaveToState when it changes. Copies start without it.
	public virtual void LoadState(ConfigFile file) { }

	public virtual void SaveState(ConfigFile file) { }

	protected void SaveToState()
	{
		WidgetState.Save(this);
	}

	// Writes this widget to the layout file.
	public void SaveToLayout()
	{
		LayoutLoader.SaveWidget(this);
	}

	// Puts the values into the file object. The caller writes it to disk.
	public virtual void Save(ConfigFile file)
	{
		string section = Name;

		file.SetValue(section, "type", Type);
		file.SetValue(section, "position", ChosenPosition);
		file.SetValue(section, "scale", Scale.X);
		file.SetValue(section, "layer", ZIndex);
		file.SetValue(section, "flip_h", FlipH);
		file.SetValue(section, "flip_v", FlipV);
		if (HasTransparency)
			file.SetValue(section, "transparency", Transparency);
		file.SetValue(section, "dim", Dim);

		SaveFlag(file, "deleted", Deleted);
		SaveFlag(file, "hidden", IsHidden);
		SaveFlag(file, "locked", IsLocked);
	}

	// Only written while set, so the file stays tidy.
	private void SaveFlag(ConfigFile file, string key, bool value)
	{
		string section = Name;

		if (value)
			file.SetValue(section, key, true);
		else if (file.HasSectionKey(section, key))
			file.EraseSectionKey(section, key);
	}
}
