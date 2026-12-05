using System.Collections.Generic;
using System.Linq;
using Godot;

// Which words of a randomizer are still in, and the last one that won. This is state,
// not a setting: the words themselves are never changed.
public class RandomizerPool
{
	// One entry per win while removing, so a word listed twice loses one at a time.
	// Kept while removing is off, and for words taken out of the list, until put back.
	private readonly List<string> _removed = [];

	// Empty before the first win.
	public string Winner { get; private set; } = "";

	// One word or phrase per line.
	public static List<string> Parse(string words) =>
		words.Split('\n', System.StringSplitOptions.TrimEntries
			| System.StringSplitOptions.RemoveEmptyEntries).ToList();

	// The words that can win now. With every one removed, they are all put back.
	public List<string> Draw(string words, bool removing)
	{
		List<string> all = Parse(words);
		if (!removing)
			return all;

		var left = new List<string>(all);
		foreach (string word in _removed)
			left.Remove(word);

		if (left.Count > 0)
			return left;

		PutBack();
		return all;
	}

	public void Won(string word, bool removing)
	{
		Winner = word;
		if (removing)
			_removed.Add(word);
	}

	public void PutBack()
	{
		_removed.Clear();
	}

	public void Load(ConfigFile file, string section)
	{
		Winner = file.GetValue(section, "winner", Winner).AsString();
		_removed.Clear();
		_removed.AddRange(file.GetValue(section, "removed", System.Array.Empty<string>())
			.AsStringArray());
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, "winner", Winner);
		file.SetValue(section, "removed", _removed.ToArray());
	}
}
