using System.Collections.Generic;
using Godot;

// The text of the log widget: the lines that match the search, newest at the bottom.
// The mouse can scroll it back, select and copy (Ctrl+C or the right-click menu).
// New lines wait while text is selected, as adding text would clear the selection.
public partial class LogView : RichTextLabel
{
	// What is kept to search in, and what is shown at most.
	private const int Kept = 1000;
	private const int MaxShown = 500;

	private readonly List<LogLine> _lines = [];
	// Lines that matched while a selection was held, in order.
	private readonly List<LogLine> _held = [];
	// The lines Load added, until EndLoad: one of them may also arrive through Add.
	private HashSet<LogLine> _loaded;
	private LogQuery _query = LogQuery.Everything;
	private bool _underline;
	private bool _strikethrough;
	private LogLook _look = new();
	// What the shown lines were last built for.
	private int _lookShown;
	// Whether anything is shown yet, to know when a new line needs a line break.
	private bool _any;

	public LogView()
	{
		ScrollFollowing = true;
		VerticalAlignment = VerticalAlignment.Bottom;
		SelectionEnabled = true;
		ContextMenuEnabled = true;
		// Or lines from our own text would be read as BBCode. AddText never is.
		BbcodeEnabled = false;
		SizeFlagsVertical = SizeFlags.ExpandFill;
	}

	public override void _Process(double delta)
	{
		// The selection was cleared: show what waited.
		if (_held.Count > 0 && !HasSelection)
			Flush();
	}

	private bool HasSelection => GetSelectedText().Length > 0;

	// The lines from before this view existed, oldest first.
	public void Load(IEnumerable<LogLine> lines)
	{
		_lines.AddRange(lines);
		_loaded = [.. _lines];
		Trim();
		Rebuild();
	}

	// Lines that were logged while Load was being set up have been dealt with.
	public void EndLoad() => _loaded = null;

	public void Add(LogLine line)
	{
		if (_loaded?.Contains(line) == true)
			return;

		_lines.Add(line);
		Trim();

		if (!_query.Matches(line))
			return;

		if (HasSelection)
		{
			_held.Add(line);
			if (_held.Count > MaxShown)
				_held.RemoveAt(0);

			return;
		}

		// Whatever waited comes first.
		Flush();
		Show(line);
	}

	// Gives the text its look. Font, size, colour and outline are theme overrides;
	// underline, strikethrough, the parts of each line and the level colours are added per
	// line, so the lines are built again when they change.
	public void ApplyStyle(TextStyle style, LogLook look)
	{
		style.Apply(this);

		int signature = look.Signature();
		bool changed = _underline != style.Underline || _strikethrough != style.Strikethrough
			|| _look != look || _lookShown != signature;

		_underline = style.Underline;
		_strikethrough = style.Strikethrough;
		_look = look;
		_lookShown = signature;

		if (changed)
			Rebuild();
	}

	// Shows only the lines that match. Also clears a selection.
	public void SetQuery(LogQuery query)
	{
		_query = query;
		Rebuild();
	}

	private void Trim()
	{
		if (_lines.Count > Kept)
			_lines.RemoveRange(0, _lines.Count - Kept);
	}

	private void Flush()
	{
		foreach (LogLine line in _held)
			Show(line);

		_held.Clear();
	}

	// Empties the label and adds the last matching lines again.
	private void Rebuild()
	{
		Clear();
		_held.Clear();
		_any = false;

		var matching = new List<LogLine>();
		for (int i = _lines.Count - 1; i >= 0 && matching.Count < MaxShown; i--)
		{
			if (_query.Matches(_lines[i]))
				matching.Add(_lines[i]);
		}

		for (int i = matching.Count - 1; i >= 0; i--)
			Show(matching[i]);
	}

	// Only AddText and PushColor are used, never BBCode: lines can hold viewers' chat.
	private void Show(LogLine line)
	{
		if (_any)
			Newline();

		_any = true;

		PushColor(_look.ColourOf(line.Level));
		if (_underline)
			PushUnderline();
		if (_strikethrough)
			PushStrikethrough();

		AddText(_look.Format(line));

		// Each push is ended in turn, the last one first.
		int open = 1 + (_underline ? 1 : 0) + (_strikethrough ? 1 : 0);
		for (int i = 0; i < open; i++)
			Pop();

		while (GetParagraphCount() > MaxShown)
			RemoveParagraph(0);
	}
}
