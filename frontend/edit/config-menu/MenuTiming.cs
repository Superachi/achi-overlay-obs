using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Godot;

// Logs where the time goes when a config menu opens: building it, adding it to the
// tree, the frames that follow, and each kind of row.
public static class MenuTiming
{
	// Enough for the layouts a menu waits for and the first frames it is shown.
	private const int Frames = 8;

	// Every row of the last menu, with how long creating it took.
	private static readonly List<(WidgetProperty Property, ulong Build)> _rows = [];
	private static ulong _last;

	// Right before a menu is built.
	public static void Start()
	{
		_rows.Clear();
		_last = Time.GetTicksUsec();
	}

	// The time since Start or the previous Lap.
	public static string Lap()
	{
		ulong now = Time.GetTicksUsec();
		string lap = Ms(now - _last);
		_last = now;
		return lap;
	}

	// Call once a row is created, with the time from before that.
	public static void Row(WidgetProperty property, ulong before)
	{
		_rows.Add((property, Time.GetTicksUsec() - before));
	}

	// Call once the menu is in the tree. Waits a few frames, then logs everything.
	public static async void Report(Node menu, string title, string built, string added)
	{
		SceneTree tree = menu.GetTree();
		Node parent = menu.GetParent();
		var frames = new List<string>();
		ulong last = Time.GetTicksUsec();
		for (int frame = 0; frame < Frames; frame++)
		{
			await tree.ToSignal(tree, SceneTree.SignalName.ProcessFrame);
			ulong now = Time.GetTicksUsec();
			frames.Add(Ms(now - last));
			last = now;
		}

		Log.Info($"timing {title}: built {built}, added {added} ms");
		Log.Info($"timing {title}: next frames {string.Join(" ", frames)} ms");
		ReportKinds(parent, title);
	}

	// Adding a menu to the tree enters all its rows at once, so each row is created
	// again and added by itself, with and without its tooltip. This is a hitch of
	// its own, after the frames above.
	private static void ReportKinds(Node parent, string title)
	{
		var probe = new VBoxContainer { Visible = false };
		parent.AddChild(probe);
		var timed = _rows.Select(row => (
			Name: NameOf(row.Property),
			row.Build,
			Add: TimeAdd(probe, row.Property),
			Bare: TimeAdd(probe, row.Property with { Tooltip = "" }))).ToList();
		probe.QueueFree();

		// The costliest first.
		foreach (var kind in timed.GroupBy(row => row.Name)
			.OrderByDescending(kind => kind.Sum(row => (long)(row.Build + row.Add))))
		{
			Log.Info($"timing {title}: {kind.Count()} x {kind.Key}:"
				+ $" build {Ms(Sum(kind.Select(row => row.Build)))},"
				+ $" add {Ms(Sum(kind.Select(row => row.Add)))},"
				+ $" add without tooltip {Ms(Sum(kind.Select(row => row.Bare)))} ms");
		}
	}

	// How long adding one new row to the tree takes, in microseconds.
	private static ulong TimeAdd(Node probe, WidgetProperty property)
	{
		var slot = new PopInSlot(PropertyRow.Create(property, resetSpace: true));
		ulong before = Time.GetTicksUsec();
		probe.AddChild(slot);
		return Time.GetTicksUsec() - before;
	}

	private static string NameOf(WidgetProperty property)
	{
		return property is TextProperty { Multiline: true }
			? "TextArea"
			: property.GetType().Name.Replace("Property", "");
	}

	private static ulong Sum(IEnumerable<ulong> times)
	{
		return times.Aggregate(0UL, (sum, time) => sum + time);
	}

	private static string Ms(ulong microseconds)
	{
		return (microseconds / 1000.0).ToString("0.0", CultureInfo.InvariantCulture);
	}
}
