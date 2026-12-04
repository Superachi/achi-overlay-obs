// Lists every setting that exists, with its default value.
public class AppConfig
{
	public TwitchConfig Twitch { get; } = new();
	public TopBarConfig TopBar { get; } = new();
	public BackgroundConfig Background { get; } = new();
}
