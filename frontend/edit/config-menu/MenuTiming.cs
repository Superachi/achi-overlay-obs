using System.Collections.Generic;
using System.Linq;
using Godot;

// Logs where the time goes when a config menu opens: building it, adding it to the
// tree, each kind of row, and the frames that follow.
public static class MenuTiming
{
	// Enough for the layouts a menu waits for and the first frames it is shown.
	private const int Frames = 8;

	private static readonly Dictionary<string, Kind> _kinds = [];
	private static ulong _start;
	private static ulong _last;

	// Right before a menu is built.
	public static void Start()
	{
		_kinds.Clear();
		_start = _last = Time.GetTicksUsec();
	}

	// The time since Start or the previous Lap.
	public static string Lap()
	{
		ulong now = Time.GetTicksUsec();
		string lap = Ms(now - _last);
		_last = now;
		return lap;
	}

	// Call right before the slot is added to its list, with the time from before its
	// row was created. Adding it to the tree is timed once that happens.
	public static void Row(WidgetProperty property, Control slot, ulong before)
	{
		string name = property.GetType().Name.Replace("Property", "");
		if (property is TextProperty { Multiline: true })
			name = "TextArea";

		if (!_kinds.TryGetValue(name, out Kind kind))
			_kinds[name] = kind = new Kind();

		kind.Count++;
		kind.Build += Time.GetTicksUsec() - before;

		ulong entering = 0;
		slot.TreeEntered += () => entering = Time.GetTicksUsec();
		// After all of its children are ready too.
		slot.Ready += () =>
		{
			ulong took = Time.GetTicksUsec() - entering;
			kind.Enter += took;
			kind.Slowest = ulong.Max(kind.Slowest, took);
		};
	}

	// Call once the menu is in the tree. Waits a few frames, then logs everything.
	public static async void Report(Node menu, string title, string built, string added)
	{
		SceneTree tree = menu.GetTree();
		var frames = new List<string>();
		ulong last = Time.GetTicksUsec();
		for (int frame = 0; frame < Frames; frame++)
		{
			await menu.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
			ulong now = Time.GetTicksUsec();
			frames.Add(Ms(now - last));
			last = now;
		}

		Log.Info($"timing {title}: built {built}, added {added} ms");
		Log.Info($"timing {title}: next frames {string.Join(" ", frames)} ms");
		// The costliest first.
		foreach ((string name, Kind kind) in _kinds.OrderByDescending(pair => pair.Value.Total))
		{
			Log.Info($"timing {title}: {kind.Count} x {name}: build {Ms(kind.Build)},"
				+ $" enter {Ms(kind.Enter)}, slowest enter {Ms(kind.Slowest)} ms");
		}
	}

	private static string Ms(ulong microseconds)
	{
		return (microseconds / 1000.0).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
	}

	// What all rows of one kind took together, in microseconds.
	private class Kind
	{
		public int Count;
		public ulong Build;
		public ulong Enter;
		public ulong Slowest;

		public ulong Total => Build + Enter;
	}
}
