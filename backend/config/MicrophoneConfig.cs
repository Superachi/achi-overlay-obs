// The [microphone] section of the config file. The values here are the defaults.
public class MicrophoneConfig
{
	// What Windows uses unless told otherwise.
	public const string DefaultDevice = "Default";

	// The name of the microphone the overlay listens to.
	public string Device { get; set; } = DefaultDevice;
}
