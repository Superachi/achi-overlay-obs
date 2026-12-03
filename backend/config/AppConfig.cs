// Lists every setting that exists, with its default value.
public class AppConfig
{
	public TwitchConfig Twitch { get; } = new();
	public OverlayConfig Overlay { get; } = new();
}
