using Godot;

// Where a card's accessory is: beside the name and text together, or beside the name
// alone. Saved as a number: don't reorder. The first four are IconSide's.
public enum AccessorySide { Left, Right, Above, Below, NameLeft, NameRight }

// Something to show with the message, such as the sender's picture.
public partial class ChatCard
{
	// Null without one.
	private Control _accessory;
	// What the accessory was last placed by, or null before the first time.
	private (AccessorySide Side, int Spacing, bool AlignRight, bool NameBeside)? _placed;
	private (AccessorySide Side, int Spacing) _wanted = (AccessorySide.Left, 0);

	// Set once; position it with PlaceAccessory.
	public Control Accessory
	{
		set
		{
			_accessory = value;
			_outer.AddChild(value);
			PlaceAccessory(_wanted.Side, _wanted.Spacing);
		}
	}

	// Where the accessory is and the room between. Aligned right swaps left and right, as
	// the icon moves. With the name beside the text there is no line of its own to join,
	// so the name positions put it left of both. Cheap enough to call every frame.
	public void PlaceAccessory(AccessorySide side, int spacing)
	{
		_wanted = (side, spacing);
		(AccessorySide, int, bool, bool) placed = (side, spacing, _alignRight, _style.NameBeside);
		if (_accessory is null || _placed == placed)
			return;

		_placed = placed;
		bool byName = side is AccessorySide.NameLeft or AccessorySide.NameRight;
		if (byName && _style.NameBeside)
		{
			side = AccessorySide.Left;
			byName = false;
		}

		if (_alignRight)
			side = Mirrored(side);

		if (byName)
		{
			MoveTo(_name);
			_name.Follow(_accessory, side == AccessorySide.NameRight, spacing);
			return;
		}

		_name.Follow(null, false, 0);
		MoveTo(_outer);
		_accessory.SizeFlagsHorizontal = SizeFlags.ShrinkCenter;
		_accessory.SizeFlagsVertical = SizeFlags.ShrinkCenter;
		_outer.Vertical = side is AccessorySide.Above or AccessorySide.Below;
		_outer.MoveChild(_accessory, side is AccessorySide.Left or AccessorySide.Above ? 0 : -1);
		_outer.AddThemeConstantOverride("separation", spacing);
	}

	private static AccessorySide Mirrored(AccessorySide side) => side switch
	{
		AccessorySide.Left => AccessorySide.Right,
		AccessorySide.Right => AccessorySide.Left,
		AccessorySide.NameLeft => AccessorySide.NameRight,
		AccessorySide.NameRight => AccessorySide.NameLeft,
		_ => side,
	};

	private void MoveTo(Control parent)
	{
		if (_accessory.GetParent() == parent)
			return;

		_accessory.GetParent().RemoveChild(_accessory);
		parent.AddChild(_accessory);
	}
}
