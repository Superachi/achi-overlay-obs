using System;
using System.Collections.Generic;

// What the log widget's search bar types: plain words and "field:value" terms, such as
//   level:warn category:twitch slot:Intro timeout
// A plain word must be somewhere in the line's text (time, category and message), a
// field term must match the property of that name. Everything is a case-insensitive
// substring, and every term has to match. No regular expressions.
public sealed class LogQuery
{
	// Matches every line.
	public static readonly LogQuery Everything = new([], []);

	private readonly string[] _words;
	private readonly (string Field, string Value)[] _fields;

	private LogQuery(string[] words, (string, string)[] fields)
	{
		_words = words;
		_fields = fields;
	}

	public bool IsEmpty => _words.Length == 0 && _fields.Length == 0;

	public static LogQuery Parse(string text)
	{
		var words = new List<string>();
		var fields = new List<(string, string)>();

		foreach (string term in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
		{
			int colon = term.IndexOf(':');
			// "12:30:01" is a time, not a field: a field name starts with a letter.
			if (colon > 0 && colon < term.Length - 1 && IsName(term[..colon]))
				fields.Add((term[..colon], term[(colon + 1)..]));
			else
				words.Add(term);
		}

		return new LogQuery(words.ToArray(), fields.ToArray());
	}

	public bool Matches(LogLine line)
	{
		foreach (string word in _words)
		{
			if (!Has(line.Text, word))
				return false;
		}

		foreach ((string field, string value) in _fields)
		{
			if (!FieldMatches(line, field, value))
				return false;
		}

		return true;
	}

	private static bool FieldMatches(LogLine line, string field, string value)
	{
		if (field.Equals("level", StringComparison.OrdinalIgnoreCase))
			return Has(line.Level.ToString(), value);

		if (field.Equals("category", StringComparison.OrdinalIgnoreCase))
			return Has(line.Category, value);

		// A property the line doesn't have doesn't match.
		foreach ((string name, object property) in line.Properties)
		{
			if (name.Equals(field, StringComparison.OrdinalIgnoreCase))
				return Has(property?.ToString() ?? "", value);
		}

		return false;
	}

	private static bool Has(string text, string part) =>
		text.Contains(part, StringComparison.OrdinalIgnoreCase);

	private static bool IsName(string text)
	{
		if (!char.IsLetter(text[0]))
			return false;

		foreach (char c in text)
		{
			if (!char.IsLetterOrDigit(c) && c != '_')
				return false;
		}

		return true;
	}
}
