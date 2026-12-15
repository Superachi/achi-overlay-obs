using System;
using System.Linq;
using Godot;

// The corner where pop-ups appear: the bottom right of the free area, so below the top
// bar when it is at the bottom. At most a few at a time, the newest at the bottom.
public partial class ToastStack : CanvasLayer
{
	// Above the top bar (2), below modals (50).
	private const int StackLayer = 10;
	private const int MostShown = 3;
	private const int Margin = 12;
	private const int Gap = 8;

	private readonly VBoxContainer _column = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
	private readonly Func<Rect2> _freeArea;

	// Godot needs a constructor without parameters.
	public ToastStack() { }

	public ToastStack(Func<Rect2> freeArea)
	{
		_freeArea = freeArea;
		Layer = StackLayer;
		_column.AddThemeConstantOverride("separation", Gap);
		AddChild(_column);
	}

	public override void _EnterTree() => Notifications.Posted += OnPosted;

	public override void _ExitTree() => Notifications.Posted -= OnPosted;

	public override void _Process(double delta)
	{
		_column.ResetSize();
		Rect2 free = _freeArea();
		_column.Position = (free.End - _column.Size - new Vector2(Margin, Margin)).Round();
	}

	// Any thread: the card is made on the main one.
	private void OnPosted(Notification notification)
	{
		Callable.From(() => Add(notification)).CallDeferred();
	}

	private void Add(Notification notification)
	{
		Toast[] shown = _column.GetChildren().OfType<Toast>().Where(toast => !toast.IsClosing).ToArray();

		Toast same = shown.FirstOrDefault(toast => toast.Notification.Matches(notification));
		if (same is not null)
		{
			same.Repeat(notification);
			return;
		}

		// Room for the new one: the oldest goes to the list.
		for (int index = 0; index <= shown.Length - MostShown; index++)
			shown[index].Close(collect: true, fade: false);

		_column.AddChild(new Toast(notification));
	}
}
