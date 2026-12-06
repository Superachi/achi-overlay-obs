using System;
using System.Runtime.InteropServices;
using Godot;

// Knows which files are being dragged over the window, which Godot doesn't tell.
// It stands in front of Godot's own drop target and passes everything on, so drops
// still arrive through Window.FilesDropped. Windows only; elsewhere Files stays null.
public partial class FileDrag : Node
{
	private static readonly Logger _log = Log.For("Window");

	// Where Windows keeps the drop target a window has registered.
	private const string TargetProperty = "OleDropTargetInterface";

	private IntPtr _window;
	private IDropTarget _godot;

	// The paths over the window right now, or null while nothing is.
	public static string[] Files { get; private set; }

	public override void _Ready()
	{
		if (!OperatingSystem.IsWindows())
			return;

		_window = new IntPtr(DisplayServer.WindowGetNativeHandle(DisplayServer.HandleType.WindowHandle));
		IntPtr registered = _window == IntPtr.Zero ? IntPtr.Zero : GetProp(_window, TargetProperty);
		if (registered == IntPtr.Zero)
		{
			_log.Warning("Files hovering over the window can't be seen: no drop target found.");
			return;
		}

		// Holds on to it while it is not registered.
		_godot = (IDropTarget)Marshal.GetObjectForIUnknown(registered);
		Register(new Watcher(_godot));
	}

	// Puts Godot's own back.
	public override void _ExitTree()
	{
		Files = null;
		if (_godot is not null)
			Register(_godot);
	}

	private void Register(IDropTarget target)
	{
		RevokeDragDrop(_window);
		int result = RegisterDragDrop(_window, target);
		if (result == 0)
			return;

		_log.Warning("Could not watch for dragged files, error {Error}.", result.ToString("X8"));
		if (target != _godot)
			RegisterDragDrop(_window, _godot);
	}

	[DllImport("user32.dll", EntryPoint = "GetPropW", CharSet = CharSet.Unicode)]
	private static extern IntPtr GetProp(IntPtr window, string name);

	[DllImport("ole32.dll")]
	private static extern int RegisterDragDrop(IntPtr window, IDropTarget target);

	[DllImport("ole32.dll")]
	private static extern int RevokeDragDrop(IntPtr window);

	// Notes what is dragged, then lets Godot do as it would.
	private class Watcher(IDropTarget next) : IDropTarget
	{
		public int DragEnter(IntPtr data, uint keys, ScreenPoint point, ref uint effect)
		{
			Files = DraggedFiles.Read(data);
			return next.DragEnter(data, keys, point, ref effect);
		}

		public int DragOver(uint keys, ScreenPoint point, ref uint effect)
		{
			return next.DragOver(keys, point, ref effect);
		}

		public int DragLeave()
		{
			Files = null;
			return next.DragLeave();
		}

		public int Drop(IntPtr data, uint keys, ScreenPoint point, ref uint effect)
		{
			Files = null;
			return next.Drop(data, keys, point, ref effect);
		}
	}
}
