using System;
using System.Linq;
using Godot;

// A zone that takes a dropped file and shows its name. Below it a small reset button,
// a play button for files that can be played, one to browse for a file, and one to
// configure it where there is more to set, or one to pick an installed file.
public partial class FileField : VBoxContainer
{
	private static readonly Logger _log = Log.For("Edit");

	private readonly FileProperty _property;
	private readonly DropZone _zone = new();
	private readonly TextureRect _icon = new() { StretchMode = TextureRect.StretchModeEnum.KeepCentered };
	// The file's name, or else what to do.
	private readonly Label _text = new()
	{
		HorizontalAlignment = HorizontalAlignment.Center,
		// A long name wraps, so it never widens the menu.
		AutowrapMode = TextServer.AutowrapMode.WordSmart,
	};
	// Null for files that can't be played.
	private readonly ActionButton _play;
	// What is shown now, or null before the first time.
	private string _shown;

	// Godot needs a constructor without parameters.
	public FileField() { }

	public FileField(FileProperty property)
	{
		_property = property;

		AddChild(_zone);

		var rows = new VBoxContainer();
		rows.AddChild(_icon);
		rows.AddChild(_text);
		_zone.AddChild(rows);
		_zone.Tinted = [_icon, _text];

		var buttons = new HBoxContainer();
		AddChild(buttons);
		FieldStart.AddTo(buttons, property.Reset, "Remove the file");
		if (property.Play is not null)
		{
			_play = new ActionButton(new MenuEntry("Play", property.Play,
				Icon: Icons.Load("volume-high")))
			{
				SizeFlagsHorizontal = SizeFlags.ExpandFill,
			};
			buttons.AddChild(_play);
		}
		buttons.AddChild(new ActionButton(new MenuEntry("Browse file", Browse))
		{
			SizeFlagsHorizontal = SizeFlags.ExpandFill,
		});
		if (property.PickInstalled is not null)
		{
			buttons.AddChild(new LinkedButton("System fonts", property.PickInstalled)
			{
				SizeFlagsHorizontal = SizeFlags.ExpandFill,
			});
		}
		if (property.Configure is not null)
		{
			buttons.AddChild(new LinkedButton("Configure", property.Configure)
			{
				SizeFlagsHorizontal = SizeFlags.ExpandFill,
			});
		}

		Show(property.Get());
	}

	public override void _EnterTree()
	{
		GetWindow().FilesDropped += OnFilesDropped;
	}

	public override void _ExitTree()
	{
		// The window outlives this node, so unsubscribe.
		GetWindow().FilesDropped -= OnFilesDropped;
	}

	// Follows changes, such as a drop or an undo.
	public override void _Process(double delta)
	{
		_zone.Hovered = !Modal.Blocks(this) && FileDrag.Files is [string first, ..] && Takes(first)
			&& IsOnZone(DropPoint.In(this));

		if (_shown != _property.Get())
			Show(_property.Get());
	}

	private void Show(string file)
	{
		_shown = file;
		_icon.Texture = Icons.Load(file == "" ? "upload" : "file");
		_text.Text = file == "" ? _property.Prompt : file;
		// Nothing to play without a file.
		if (_play is not null)
			_play.Disabled = file == "";
	}

	// The system's own file dialog, showing only the files we take.
	private void Browse()
	{
		string types = string.Join(",", _property.Extensions.Select(e => $"*.{e}"));
		var dialog = new FileDialog
		{
			UseNativeDialog = true,
			Access = FileDialog.AccessEnum.Filesystem,
			FileMode = FileDialog.FileModeEnum.OpenFile,
			Filters = [types],
			Title = _property.Label,
		};
		dialog.FileSelected += file =>
		{
			Import(file);
			dialog.QueueFree();
		};
		dialog.Canceled += dialog.QueueFree;
		// Our child, so closing the menu takes it along.
		AddChild(dialog);
		dialog.PopupCentered();
	}

	private void OnFilesDropped(string[] files)
	{
		// Only the first of several.
		if (!Modal.Blocks(this) && files.Length > 0 && IsOnZone(DropPoint.In(this))
			&& !Toast.Covers(GetTree(), DropPoint.In(this)))
			Import(files[0]);
	}

	private void Import(string file)
	{
		if (Takes(file))
			_property.Import(file);
		else
			Refuse(file);
	}

	// The file name only: the folder may have the user's name in it.
	private void Refuse(string file)
	{
		string name = System.IO.Path.GetFileName(file);
		_log.Warning("\"{File}\" is not a file for {Setting}.", name, _property.Label);
		Notifications.Warning("Can't use that file",
			$"{_property.Label} takes {string.Join(", ", _property.Extensions.Select(e => e.ToUpperInvariant()))} files, " +
			$"not \"{name}\".");
	}

	private bool Takes(string file)
	{
		return _property.Extensions.Contains(file.GetExtension().ToLowerInvariant());
	}

	// Whether the point is on the zone, and not on a part that is scrolled away or
	// under another panel.
	private bool IsOnZone(Vector2 point)
	{
		if (!_zone.IsVisibleInTree() || !_zone.GetGlobalRect().HasPoint(point)
			|| FloatingPanel.Hides(this, point))
			return false;

		for (Node node = GetParent(); node is Control parent; node = node.GetParent())
		{
			if (parent.ClipContents && !parent.GetGlobalRect().HasPoint(point))
				return false;
		}

		return true;
	}
}
