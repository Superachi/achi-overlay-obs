using System;
using System.Globalization;

// The local time written as a typed .NET format says, such as "HH:mm:ss" or
// "hh:mm tt". Shows the default one for an empty or unreadable format.
public class ClockFormat
{
	public const string Default = "HH:mm";

	// The last format that failed, so it isn't tried again every frame.
	private string _unreadable;

	public string Now(string format)
	{
		DateTime now = DateTime.Now;
		if (!string.IsNullOrEmpty(format) && format != _unreadable)
		{
			try
			{
				// A letter on its own would be read as one of .NET's ready-made formats.
				return now.ToString(format.Length == 1 ? $"%{format}" : format,
					CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
				_unreadable = format;
			}
		}

		return now.ToString(Default, CultureInfo.InvariantCulture);
	}
}
