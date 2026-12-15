using System;
using System.Linq;
using Godot;

// The corner where pop-ups appear: the bottom right of the free area, so below the top
// bar when it is at the bottom. At most a few at a time, the newest at the bottom.
// We place the pop-ups ourselves, not a container, so that they glide up when a new one
// arrives and glide down when one leaves.
public partial class ToastStack : CanvasLayer
{
	// Above the top bar (2), below modals (50).
	private const int StackLayer = 10;
	private const int MostShown = 3;
	private const int Margin = 12;
	private const int Gap = 8;

	private readonly Control _toasts = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
	private readonly Func<Rect2> _freeArea;

	// Godot needs a constructor without parameters.
	public ToastStack() { }

	public ToastStack(Func<Rect2> freeArea)
	{
		_freeArea = freeArea;
		Layer = StackLayer;
		AddChild(_toasts);
	}

	public override void _EnterTree() => Notifications.Posted += OnPosted;

	public override void _ExitTree() => Notifications.Posted -= OnPosted;

	// From the bottom up: the newest rests on the corner, the older ones above it. A
	// pop-up that is leaving stays where it is, while the others close the gap.
	public override void _Process(double delta)
	{
		Rect2 free = _freeArea();
		float x = free.End.X - Toast.Width - Margin;
		float bottom = free.End.Y - Margin;

		foreach (Toast toast in Shown().Reverse())
		{
			toast.ResetSize();
			bottom -= toast.Size.Y;
			toast.GlideTo(new Vector2(x, bottom), delta);
			bottom -= Gap;
		}
	}

	// Oldest first.
	private Toast[] Shown()
	{
		return _toasts.GetChildren().OfType<Toast>().Where(toast => !toast.IsClosing).ToArray();
	}

	// Any thread: the card is made on the main one.
	private void OnPosted(Notification notification)
	{
		Callable.From(() => Add(notification)).CallDeferred();
	}

	private void Add(Notification notification)
	{
		// A deferred call can arrive after we are gone, such as at shutdown.
		if (!IsInstanceValid(this) || !IsInsideTree())
			return;

		Toast[] shown = Shown();

		Toast same = shown.FirstOrDefault(toast => toast.Notification.Matches(notification));
		if (same is not null)
		{
			same.Repeat(notification);
			return;
		}

		// Room for the new one: the oldest goes to the list.
		for (int index = 0; index <= shown.Length - MostShown; index++)
			shown[index].Close(collect: true, fade: false);

		_toasts.AddChild(new Toast(notification));
	}
}
