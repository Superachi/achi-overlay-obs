// Lists every setting that exists, with its default value.
public class AppConfig
{
	public TwitchConfig Twitch { get; } = new();
	public TopBarConfig TopBar { get; } = new();
	public BackgroundConfig Background { get; } = new();
	public EditConfig Edit { get; } = new();
	public LayerListConfig LayerList { get; } = new();
	public LogConfig Log { get; } = new();
	public NotificationsConfig Notifications { get; } = new();
	public MicrophoneConfig Microphone { get; } = new();
}
