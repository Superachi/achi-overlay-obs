using Godot;

// Base for everything on the overlay that can be moved, scaled and layered.
// The node's Name is the widget's id, and its section in the layout file.
// Subclasses override Load and Save for their own settings, and call base.
public abstract partial class OverlayWidget : Control
{
	// How much of a widget has to stay on the screen, whatever repositions it.
	public const float MinVisible = 20;

	// Written to the layout file, so we know which class to create when loading.
	protected abstract string Type { get; }

	// The area the widget covers on the screen, which can be clicked in edit mode.
	public Rect2 Bounds => new(Position, Size * Scale);

	// The allowed position nearest to the wanted one. Give the scale if the widget
	// is about to get a new one.
	public Vector2 KeepOnScreen(Vector2 position, float? scale = null)
	{
		Vector2 size = Size * (scale ?? Scale.X);
		Vector2 lowest = Vector2.One * MinVisible - size;
		Vector2 highest = GetViewportRect().Size - Vector2.One * MinVisible;

		return position.Clamp(lowest, highest);
	}

	// The right-click menu in edit mode. Subclasses can add to base.Menu(actions),
	// or return a list of their own.
	public virtual MenuEntry[] Menu(WidgetActions actions) => actions.Defaults(this);

	// Values missing from the file keep what the widget already has.
	public virtual void Load(ConfigFile file)
	{
		string section = Name;

		Position = file.GetValue(section, "position", Position).AsVector2();
		ZIndex = file.GetValue(section, "layer", ZIndex).AsInt32();

		// One number, so a widget can't be stretched out of proportion.
		float scale = file.GetValue(section, "scale", Scale.X).AsSingle();
		Scale = new Vector2(scale, scale);
	}

	// Puts the values into the file object. The caller writes it to disk.
	public virtual void Save(ConfigFile file)
	{
		string section = Name;

		file.SetValue(section, "type", Type);
		file.SetValue(section, "position", Position);
		file.SetValue(section, "scale", Scale.X);
		file.SetValue(section, "layer", ZIndex);
	}
}
