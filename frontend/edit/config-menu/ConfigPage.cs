using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// One page of the config menu: its groups of settings, in a list that scrolls. It is
// empty until shown, then builds its rows over frames, and does nothing while hidden.
public partial class ConfigPage : SmoothScroll
{
	// Between settings, which are two lines each.
	private const int SettingGap = 12;
	// Frames the rows must be unchanged before the panel measures us, and before the
	// scrollbar shows, which leaves the panel time to grow first.
	private const int LaidOutFrames = 2;
	private const int ScrollbarFrames = 4;
	// The time per frame for building rows, in microseconds.
	private const ulong RowBudget = 8000;

	private static readonly Logger _log = Log.For("Edit");

	private readonly ConfigTab _tab;
	private readonly VBoxContainer _rows = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
	// What a search and the settings' conditions hide and show, per built group.
	private readonly List<Group> _groups = [];
	private string _search = "";
	// The rows still to be built.
	private readonly IEnumerator<bool> _pending;
	// Spent on building so far, in microseconds.
	private ulong _buildTime;
	// Seconds until the next built row may pop in, so they come in from the top.
	private double _popWait;
	// Frames since the rows last changed, counted while built.
	private int _stillFrames;

	public bool IsBuilt { get; private set; }
	// Built, and since then laid out, so ContentSize can be trusted.
	public bool IsLaidOut => _stillFrames >= LaidOutFrames;
	public bool IsScrollbarBack => _stillFrames >= ScrollbarFrames;
	// The content height the panel last made room for, so it knows when we outgrow it.
	public float FittedHeight { get; set; }
	public bool IsSearching => _search != "";
	// What the rows shown need, without room for a scrollbar.
	public Vector2 ContentSize => _rows.GetCombinedMinimumSize();

	// Godot needs a constructor without parameters.
	public ConfigPage() { }

	// Hidden and empty at first. Each text area is handed to onTextArea.
	public ConfigPage(ConfigTab tab, Action<TextArea> onTextArea)
	{
		_tab = tab;
		Visible = false;
		SizeFlagsVertical = SizeFlags.ExpandFill;
		HorizontalScrollMode = ScrollMode.Disabled;
		VerticalScrollMode = ScrollMode.ShowNever;

		_rows.AddThemeConstantOverride("separation", SettingGap);
		AddPadded(_rows);
		_pending = Build(onTextArea).GetEnumerator();
		VisibilityChanged += PauseWhileHidden;
	}

	public override void _Ready()
	{
		PauseWhileHidden();
	}

	// Conditions can change at any time, also by an undo.
	public override void _Process(double delta)
	{
		base._Process(delta);
		_popWait = Math.Max(0, _popWait - delta);

		if (!IsBuilt)
			BuildRows();

		Refresh();

		if (IsBuilt && !IsScrollbarBack && ++_stillFrames == ScrollbarFrames)
			VerticalScrollMode = ScrollMode.Auto;
	}

	// Until the rows have stopped changing, so it doesn't flash or keep resizing. Not
	// if it is on screen already: taking it away would be a flash of its own.
	public void HoldScrollbar()
	{
		if (GetVScrollBar().IsVisibleInTree())
			return;

		VerticalScrollMode = ScrollMode.ShowNever;
		_stillFrames = 0;
	}

	// Shows only the settings that match. An empty search matches everything. False
	// if nothing is left, also for settings that have no row yet.
	public bool Filter(string search)
	{
		_search = search;
		Refresh();
		return _tab.Groups.Any(group =>
			group.Properties.Any(property => IsWanted(property, group.Title)));
	}

	// A hidden page, and so every field on it, does nothing each frame. The fields
	// catch up on the first frame it is shown again.
	private void PauseWhileHidden()
	{
		ProcessMode = Visible ? ProcessModeEnum.Inherit : ProcessModeEnum.Disabled;
	}

	// As many rows as fit in this frame's time.
	private void BuildRows()
	{
		ulong start = Time.GetTicksUsec();
		IsBuilt = !FrameBudget.Run(RowBudget, _pending.MoveNext);
		_buildTime += Time.GetTicksUsec() - start;

		if (IsBuilt)
		{
			_log.Debug("Built tab {Tab}: {Count} settings in {Milliseconds} ms", _tab.Name,
				_groups.Sum(group => group.Settings.Count), _buildTime / 1000);
		}
	}

	// Whether a setting matches the search and its condition holds.
	private bool IsWanted(WidgetProperty property, string groupTitle)
	{
		return property.Shown?.Invoke() != false
			&& SettingSearch.Matches(_search, groupTitle, property.Label);
	}

	// Shows the built settings that are wanted, and the titles and lines belonging
	// to them.
	private void Refresh()
	{
		bool revealed = false;
		bool anyAbove = false;
		foreach (Group group in _groups)
		{
			bool any = false;
			foreach ((WidgetProperty property, Control slot) in group.Settings)
			{
				bool wanted = IsWanted(property, group.Title);
				revealed |= wanted && !slot.Visible;
				slot.Visible = wanted;
				any |= wanted;
			}

			if (group.TitleSlot is not null)
				group.TitleSlot.Visible = any;
			// Only between two groups that are shown.
			if (group.Separator is not null)
				group.Separator.Visible = any && anyAbove;

			anyAbove |= any;
		}

		if (revealed)
			HoldScrollbar();
	}

	// Per group a line between it and the one above, a faded title if it has one,
	// then each setting with its name above its controls. Yields after each setting.
	private IEnumerable<bool> Build(Action<TextArea> onTextArea)
	{
		foreach (ConfigGroup group in _tab.Groups)
		{
			HSeparator separator = null;
			if (group != _tab.Groups[0])
				_rows.AddChild(separator = new HSeparator());

			PopInSlot titleSlot = null;
			if (group.Title is not null)
			{
				var title = new Label { Text = group.Title, ThemeTypeVariation = "GroupTitle" };
				titleSlot = AddSlot(title);
			}

			var settings = new List<(WidgetProperty, Control)>();
			_groups.Add(new Group(group.Title, separator, titleSlot, settings));

			// Without any reset button, the number boxes start at the left edge.
			bool resetSpace = group.Properties.Any(property => property is NumberProperty { Reset: not null });
			foreach (WidgetProperty property in group.Properties)
			{
				Control setting = PropertyRow.Create(property, resetSpace);
				// The controls come last. Asked before the slot adds a node of its own.
				if (setting.GetChild(-1) is TextArea area)
					onTextArea(area);

				settings.Add((property, AddSlot(setting)));
				yield return true;
			}
		}
	}

	// Adds it to the list, popping in after those before it.
	private PopInSlot AddSlot(Control content)
	{
		var slot = new PopInSlot(content);
		_rows.AddChild(slot);
		slot.PopIn(_popWait);
		_popWait = PopInSequence.After(_popWait);
		return slot;
	}

	// A group's controls. The separator above it and its title can be null.
	private record Group(string Title, Control Separator, Control TitleSlot,
		List<(WidgetProperty Property, Control Slot)> Settings);
}
