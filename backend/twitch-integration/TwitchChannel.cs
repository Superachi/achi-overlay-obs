using System.Text.RegularExpressions;
using Godot;

// The channel whose chat is read: one for the whole overlay. Setting it switches
// chat over and writes it to the config file.
public partial class TwitchChannel : Node
{
	private readonly IChatSource _source;
	private string _current = "";

	// Godot needs a constructor without parameters.
	public TwitchChannel() { }

	public TwitchChannel(IChatSource source, string channel)
	{
		_source = source;
		_current = Normalize(channel) ?? channel;
	}

	public string Current
	{
		get => _current;
		set
		{
			if (value == _current)
				return;

			_current = value;
			Join();
			ConfigLoader.SaveChannel(value);
		}
	}

	// The name as Twitch writes it, or null if it can't be a channel name.
	// Empty is allowed, and means no channel.
	public static string Normalize(string text)
	{
		string name = text.Trim().TrimStart('#').ToLowerInvariant();
		return Regex.IsMatch(name, "^[a-z0-9_]{0,25}$") ? name : null;
	}

	// Raised with the channel at every join, for sources that are not the main one.
	public event System.Action<string> Joined;

	public void Join()
	{
		_source.JoinChannel(_current);
		Joined?.Invoke(_current);
	}
}
