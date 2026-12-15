using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// Top bar > Microphone: the microphones that are connected, plus Default, and the one
// the overlay listens to marked. One choice for the whole overlay, kept in config.cfg,
// so it is not in the edit history. Follows microphones being plugged in and out.
public partial class MicrophonePanel : FloatingPanel
{
	private static readonly Logger _log = Log.For("Microphone");
	private static readonly Vector2 SmallestSize = new(380, 120);
	private const float ListHeight = 220;
	private const double RefreshSeconds = 1;

	private readonly SmoothScroll _scroll = new()
	{
		CustomMinimumSize = new Vector2(0, 60),
		HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
	};
	private readonly VBoxContainer _list = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
	private readonly Dictionary<string, ToggleButton> _rows = new();
	private double _wait;

	// Godot needs a constructor without parameters.
	public MicrophonePanel() { }

	public MicrophonePanel(Func<Rect2> freeArea) : base("Microphone", () => true, freeArea)
	{
		ThemeTypeVariation = "FrostedPanel";
		CustomMinimumSize = SmallestSize;
		Rows.AddChild(new HSeparator());
		_scroll.AddPadded(_list);
		Rows.AddChild(_scroll);
	}

	public override void _Ready()
	{
		base._Ready();
		Frost.Apply(this);
		Refresh();
	}

	public override void _Process(double delta)
	{
		_wait -= delta;
		if (_wait <= 0)
		{
			_wait = RefreshSeconds;
			Refresh();
		}

		string chosen = Microphone.Instance?.Device;
		foreach ((string name, ToggleButton row) in _rows)
		{
			if (row.IsOn != (name == chosen))
				row.ShowState(name == chosen);
		}

		// As high as the list, up to a limit.
		float content = _list.GetCombinedMinimumSize().Y;
		_scroll.CustomMinimumSize = new Vector2(0, Mathf.Clamp(content, 60, ListHeight));
		FitHeight(_scroll, SmallestSize);
		base._Process(delta);
	}

	// Top left of the free area, below the top bar.
	protected override void Place()
	{
		Position = FreeArea().Position + new Vector2(Padding, Padding);
	}

	// Rows are kept while their microphone is, so they don't pop in again.
	private void Refresh()
	{
		string chosen = Microphone.Instance?.Device ?? MicrophoneConfig.DefaultDevice;
		string[] names = Microphone.Devices();
		// The chosen one stays listed while unplugged, so the choice is not lost.
		if (!names.Contains(chosen))
			names = [.. names, chosen];

		foreach (string gone in _rows.Keys.Except(names).ToArray())
		{
			_rows[gone].QueueFree();
			_rows.Remove(gone);
		}

		string[] connected = Microphone.Devices();
		for (int place = 0; place < names.Length; place++)
		{
			string name = names[place];
			if (!_rows.TryGetValue(name, out ToggleButton row))
			{
				row = CreateRow(name);
				_rows[name] = row;
				_list.AddChild(row);
			}

			row.Text = connected.Contains(name) ? name : $"{name} (not connected)";
			_list.MoveChild(row, place);
		}
	}

	private static ToggleButton CreateRow(string name)
	{
		var button = new Button
		{
			ThemeTypeVariation = "RadioButton",
			// A long name is cut off, so it never widens the panel.
			ClipText = true,
			TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
		};
		var row = new ToggleButton(new MenuEntry(name), _ => { }, dotLeft: true, button: button);
		// Also on the row that is on already, which then stays on.
		button.Pressed += () => Choose(name);
		return row;
	}

	private static void Choose(string name)
	{
		Microphone microphone = Microphone.Instance;
		if (microphone is null || microphone.Device == name)
			return;

		microphone.Device = name;
		ConfigLoader.SaveMicrophone(name);
		_log.Info("Microphone choice saved");
	}
}
