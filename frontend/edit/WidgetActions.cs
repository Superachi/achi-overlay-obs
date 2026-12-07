using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// What the options in a widget's menu do. Every change goes through the history.
public class WidgetActions
{
	private static readonly Logger _log = Log.For("Edit");

	// How far a copy is placed from its original.
	private const float CopyOffset = 30;

	private readonly EditHistory _history;
	// All widgets on the overlay, asked each time, as they can come and go.
	private readonly Func<IEnumerable<OverlayWidget>> _widgets;
	// Puts a new widget on the overlay and selects it.
	private readonly Action<OverlayWidget> _add;
	private readonly Action<OverlayWidget> _showProperties;
	private readonly TwitchChannel _channel;
	private readonly TwitchAuth _auth;
	// Puts a message on screen for the user.
	private readonly Action<Modal> _showModal;

	public WidgetActions(EditHistory history, Func<IEnumerable<OverlayWidget>> widgets,
		Action<OverlayWidget> add, Action<OverlayWidget> showProperties, TwitchChannel channel,
		TwitchAuth auth, Action<Modal> showModal)
	{
		_showModal = showModal;
		_history = history;
		_widgets = widgets;
		_add = add;
		_showProperties = showProperties;
		_channel = channel;
		_auth = auth;
	}

	// What right-clicking a widget opens. A locked one can only be hidden, shown or
	// unlocked, whatever its class adds, so nothing in the menu alters it.
	public MenuEntry[] MenuFor(OverlayWidget widget)
	{
		return widget.IsLocked ? [HideEntry(widget), LockEntry(widget)] : widget.Menu(this);
	}

	// The menu every widget gets, unless its class changes it.
	public MenuEntry[] Defaults(OverlayWidget widget)
	{
		return [DeleteEntry(widget), DuplicateEntry(widget), HideEntry(widget), LockEntry(widget),
			Transform(widget), PositionEntry(widget), Ordering(widget), PropertiesEntry(widget)];
	}

	public MenuEntry DeleteEntry(OverlayWidget widget)
	{
		return new MenuEntry("Delete", () => Delete(widget),
			Icon: Icons.Load("trash-can"), Style: "PopupListDangerRow");
	}

	public void Delete(OverlayWidget widget)
	{
		_history.Delete(widget);
	}

	// Says what a click does, as the menu is made anew each time it opens.
	public MenuEntry HideEntry(OverlayWidget widget)
	{
		bool hidden = widget.IsHidden;
		return new MenuEntry(hidden ? "Show" : "Hide", () => _history.SetHidden(widget, !hidden),
			Icon: Icons.Load(hidden ? "eye" : "eye-slash"));
	}

	public MenuEntry LockEntry(OverlayWidget widget)
	{
		bool locked = widget.IsLocked;
		return new MenuEntry(locked ? "Unlock" : "Lock", () => _history.SetLocked(widget, !locked),
			Icon: Icons.Load(locked ? "lock-open" : "lock"));
	}

	public MenuEntry DuplicateEntry(OverlayWidget widget)
	{
		return new MenuEntry("Duplicate", () => Duplicate(widget), Icon: Icons.Load("copy"));
	}

	// A little down and right of the original, and on top of everything.
	public void Duplicate(OverlayWidget widget)
	{
		OverlayWidget copy = LayoutLoader.Copy(widget);
		copy.Position = widget.KeepOnScreen(widget.Position + Vector2.One * CopyOffset).Round();
		copy.ZIndex = TopLayer();
		// Also when the original is hidden, or nothing would seem to happen.
		copy.IsHidden = false;
		// The copy lands on top, where it should be clickable.
		copy.IsLocked = false;

		_add(copy);
		_history.Duplicate(widget, copy);
	}

	// A widget with default settings, on top and centred on a point, or on the screen.
	public void AddNew(string type, Vector2? centre = null)
	{
		OverlayWidget widget = LayoutLoader.New(type);
		widget.ZIndex = TopLayer();

		_add(widget);
		// Only known once it is on the overlay, as that gives it its size.
		widget.Position = centre is Vector2 point ? widget.PositionAround(point) : widget.CenteredPosition();
		_history.AddNew(widget);
	}

	public MenuEntry PropertiesEntry(OverlayWidget widget)
	{
		return new MenuEntry("Properties", () => _showProperties(widget),
			Icon: Icons.Load("wrench"));
	}

	// The numbers every widget has in its Properties panel.
	public NumberProperty[] DefaultProperties(OverlayWidget widget)
	{
		return [ScaleProperty(widget), .. TransparencyProperties(widget), DimProperty(widget)];
	}

	public NumberProperty ScaleProperty(OverlayWidget widget)
	{
		return new NumberProperty("Scale", OverlayWidget.MinScale, OverlayWidget.MaxScale, 0.01,
			() => widget.Scale.X,
			(value, scrolled) => _history.SetScale(widget, (float)value, scrolled),
			Reset: 1, Preview: value => widget.Scale = Vector2.One * (float)value)
		{
			Tooltip = "Makes the whole widget bigger or smaller. 1 is its normal size.",
		};
	}

	public NumberProperty DimProperty(OverlayWidget widget)
	{
		return new NumberProperty("Dim", 0, 1, 0.01,
			() => widget.Dim,
			(value, scrolled) => _history.SetNumber(widget, OverlayWidget.PropertyName.Dim,
				(float)value, scrolled),
			Reset: 0, Preview: value => widget.Dim = (float)value)
		{
			Tooltip = "Darkens the widget. 0 is unchanged, 1 is completely black.",
		};
	}

	// For a setting a widget keeps in an object of its own.
	public void SetSetting(OverlayWidget widget, GodotObject settings, StringName property,
		Variant value, bool scrolled = false)
	{
		_history.SetSetting(widget, settings, property, value, scrolled);
	}

	// Several such values at once, undone in one step, with a new box size if one is given.
	public void SetSettings(OverlayWidget widget, GodotObject settings,
		IEnumerable<(StringName Property, Variant Value)> values, Vector2? box = null)
	{
		_history.SetSettings(widget, settings, values, box);
	}

	// For the whole widget, unless its parts have their own.
	public NumberProperty[] TransparencyProperties(OverlayWidget widget)
	{
		return widget.HasTransparency
			? [TransparencyProperty("Transparency", widget, OverlayWidget.PropertyName.Transparency,
				"How see-through the widget is. 0 is solid, 1 is invisible.")]
			: [];
	}

	private NumberProperty TransparencyProperty(string label, OverlayWidget widget,
		StringName property, string tooltip)
	{
		return new NumberProperty(label, 0, 1, 0.01,
			() => widget.Get(property).AsSingle(),
			(value, scrolled) => _history.SetNumber(widget, property, (float)value, scrolled),
			Reset: 0, Preview: value => widget.Set(property, (float)value))
		{
			Tooltip = tooltip,
		};
	}

	// A new width and height, as one step in the edit history.
	public void Resize(BoxWidget widget, Vector2 size)
	{
		_history.Resize(widget, size);
	}

	// Width and height, for widgets with a box of their own.
	public NumberProperty[] SizeProperties(BoxWidget widget)
	{
		return [
			new NumberProperty("Width", widget.SmallestSide, BoxWidget.MaxWidth, 1,
				() => widget.Width,
				(value, _) => _history.Resize(widget, new Vector2((float)value, widget.Height)),
				Reset: widget.DefaultSize.X)
			{
				Tooltip = "How wide the widget's box is, in pixels.",
			},
			new NumberProperty("Height", widget.SmallestSide, BoxWidget.MaxHeight, 1,
				() => widget.Height,
				(value, _) => _history.Resize(widget, new Vector2(widget.Width, (float)value)),
				Reset: widget.DefaultSize.Y)
			{
				Tooltip = "How tall the widget's box is, in pixels.",
			},
		];
	}

	// The same for every chat widget, as there is one connection.
	public TextProperty ChannelProperty()
	{
		return new TextProperty("Channel", () => _channel.Current, text =>
		{
			string name = TwitchChannel.Normalize(text);
			if (name is null)
				_log.Warning("\"{Text}\" is not a Twitch channel name.", text);
			else
				_history.SetChannel(_channel, name);
		})
		{
			Tooltip = "The Twitch channel whose chat is shown. All chat widgets share it.",
		};
	}

	// Fills in the channel of the Twitch account that is logged in (issue #31), once: it
	// doesn't follow the account. Typing a channel works without any login.
	public ButtonProperty UseMyChannelProperty()
	{
		return new ButtonProperty("Use my channel", UseMyChannel)
		{
			Tooltip = "Sets the channel to the Twitch account you connected in the top bar.",
			// Only there once there is an account. The message in UseMyChannel is a backup.
			Shown = () => _auth.Login != "",
		};
	}

	private void UseMyChannel()
	{
		string name = TwitchChannel.Normalize(_auth.Login);
		if (string.IsNullOrEmpty(name))
		{
			_showModal(Modal.Notice("Use my channel",
				"Connect Twitch first, with the button in the top bar. " +
				"Then this fills in your own channel."));
			return;
		}

		_history.SetChannel(_channel, name);
	}

	public MenuEntry Transform(OverlayWidget widget)
	{
		List<MenuEntry> options = [
			new MenuEntry("Reset scale", () => ResetScale(widget)),
		];
		if (widget.CanFlipHorizontally)
			options.Add(new MenuEntry("Flip horizontally", () => FlipHorizontally(widget)));
		if (widget.CanFlipVertically)
			options.Add(new MenuEntry("Flip vertically", () => FlipVertically(widget)));

		return new MenuEntry("Transform", Children: options.ToArray(), Icon: Icons.Load("maximize"));
	}

	public MenuEntry PositionEntry(OverlayWidget widget)
	{
		return new MenuEntry("Position", Icon: Icons.Load("up-down-left-right"), Children: [
			new MenuEntry("Center on screen", () => Center(widget)),
			new MenuEntry("Center horizontally", () => CenterHorizontally(widget)),
			new MenuEntry("Center vertically", () => CenterVertically(widget)),
			AlignMenu.Create(direction => AlignToEdge(widget, direction)),
		]);
	}

	public void FlipHorizontally(OverlayWidget widget)
	{
		_history.FlipHorizontally(widget);
	}

	public void FlipVertically(OverlayWidget widget)
	{
		_history.FlipVertically(widget);
	}

	public void ResetScale(OverlayWidget widget)
	{
		_history.SetScale(widget, 1);
	}

	public void Center(OverlayWidget widget)
	{
		_history.Move(widget, widget.Position, widget.CenteredPosition());
	}

	public void CenterHorizontally(OverlayWidget widget)
	{
		_history.Move(widget, widget.Position, widget.CenteredHorizontally());
	}

	public void CenterVertically(OverlayWidget widget)
	{
		_history.Move(widget, widget.Position, widget.CenteredVertically());
	}

	public void AlignToEdge(OverlayWidget widget, Vector2I direction)
	{
		_history.Move(widget, widget.Position, widget.AlignedToEdge(direction));
	}

	public MenuEntry Ordering(OverlayWidget widget)
	{
		return new MenuEntry("Ordering", Children: [
			new MenuEntry("Send to back", () => SendToBack(widget)),
			new MenuEntry("Send to front", () => SendToFront(widget)),
		], Icon: Icons.Load("layer-group"));
	}

	// One layer below the lowest other widget, unless it is below all already.
	public void SendToBack(OverlayWidget widget)
	{
		int[] others = OtherLayers(widget);
		if (others.Length > 0 && widget.ZIndex >= others.Min())
			SetLayer(widget, others.Min() - 1);
	}

	// One layer above the highest other widget, unless it is above all already.
	public void SendToFront(OverlayWidget widget)
	{
		int[] others = OtherLayers(widget);
		if (others.Length > 0 && widget.ZIndex <= others.Max())
			SetLayer(widget, others.Max() + 1);
	}

	// One above the highest widget.
	private int TopLayer()
	{
		int highest = _widgets().Select(widget => widget.ZIndex).DefaultIfEmpty().Max();
		return Math.Min(highest + 1, (int)RenderingServer.CanvasItemZMax);
	}

	private int[] OtherLayers(OverlayWidget widget)
	{
		return _widgets().Where(other => other != widget).Select(other => other.ZIndex).ToArray();
	}

	private void SetLayer(OverlayWidget widget, int layer)
	{
		// The range Godot allows.
		layer = (int)Math.Clamp(layer, RenderingServer.CanvasItemZMin, RenderingServer.CanvasItemZMax);
		_history.Layer(widget, widget.ZIndex, layer);
	}
}
