using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

// Fills the {Name} holes of a message template from the arguments, by position.
// "{{" and "}}" are a literal brace. Without arguments the template is used as it is,
// so old calls with text that has braces keep working.
public static class LogTemplate
{
	// Returns the text, and the named values as properties.
	public static (string Text, Dictionary<string, object> Properties) Render(
		string template, object[] args)
	{
		var properties = new Dictionary<string, object>();
		if (args is null || args.Length == 0)
			return (template, properties);

		var text = new StringBuilder();
		int next = 0;

		for (int i = 0; i < template.Length; i++)
		{
			char c = template[i];
			bool doubled = i + 1 < template.Length && template[i + 1] == c;

			if ((c == '{' || c == '}') && doubled)
			{
				text.Append(c);
				i++;
			}
			else if (c == '{' && template.IndexOf('}', i) is int end and > 0)
			{
				string name = NameOf(template.Substring(i + 1, end - i - 1));
				object value = next < args.Length ? args[next] : null;
				next++;

				text.Append(Show(value));
				// A secret is not kept, not even under its name.
				if (value is not LogSecret)
					properties[name] = Plain(value);

				i = end;
			}
			else
			{
				text.Append(c);
			}
		}

		return (text.ToString(), properties);
	}

	// "Slot:l" or "@Slot" is the property "Slot".
	private static string NameOf(string hole)
	{
		int colon = hole.IndexOf(':');
		if (colon >= 0)
			hole = hole.Substring(0, colon);

		return hole.TrimStart('@', '$');
	}

	private static string Show(object value)
	{
		return value switch
		{
			null => "null",
			IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
			_ => value.ToString()
		};
	}

	// Numbers and bools stay as they are; everything else is its text. No object is walked.
	private static object Plain(object value)
	{
		return value switch
		{
			null or bool or int or long or short or byte or uint or ulong or float or double
				or decimal => value,
			_ => Show(value)
		};
	}
}
