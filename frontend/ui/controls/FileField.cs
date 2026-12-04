using System;
using System.Linq;
using Godot;

// A reset button, then a box that shows a file's name and takes one dropped on it,
// and a play button for files that can be played.
public partial class FileField : HBoxContainer
{
	private readonly FileProperty _property;
	// Looks like a box to type in, but can't be typed in.
	private readonly LineEdit _box = new()
	{
		Editable = false,
		SizeFlagsHorizontal = SizeFlags.ExpandFill,
		MouseFilter = MouseFilterEnum.Pass,
	};

	// Godot needs a constructor without parameters.
	public FileField() { }

	public FileField(FileProperty property)
	{
		_property = property;
		string types = string.Join(" or ", property.Extensions.Select(e => e.ToUpperInvariant()));
		_box.PlaceholderText = $"Drop {types} here";
		_box.Text = property.Get();

		FieldStart.AddTo(this, property.Reset, "Remove the file");
		AddChild(_box);
		if (property.Play is not null)
			AddChild(new ActionButton(new MenuEntry("Play", property.Play)));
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
		if (_box.Text != _property.Get())
			_box.Text = _property.Get();
	}

	private void OnFilesDropped(string[] files)
	{
		if (Modal.IsOpen || files.Length == 0 || !IsUnder(DropPoint.In(this)))
			return;

		// Only the first of several.
		string file = files[0];
		if (_property.Extensions.Contains(file.GetExtension().ToLowerInvariant()))
			_property.Import(file);
		else
			Log.Warning($"\"{file}\" is not a file for {_property.Label}.");
	}

	// Whether the point is on this row, and not on a part that is scrolled away.
	private bool IsUnder(Vector2 point)
	{
		if (!IsVisibleInTree() || !GetGlobalRect().HasPoint(point))
			return false;

		for (Node node = GetParent(); node is Control parent; node = node.GetParent())
		{
			if (parent.ClipContents && !parent.GetGlobalRect().HasPoint(point))
				return false;
		}

		return true;
	}
}
