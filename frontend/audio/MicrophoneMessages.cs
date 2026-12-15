// What a widget tells the user when the microphone gives no level, shared by every widget
// that shows it. Empty while all is well, or when it is just not asked for yet.
public static class MicrophoneMessages
{
	public static string For(MicrophoneStatus status)
	{
		return status switch
		{
			MicrophoneStatus.NotFound => "Microphone not found",
			MicrophoneStatus.CantOpen => "Can't open microphone",
			MicrophoneStatus.NoSignal => "No signal",
			_ => "",
		};
	}
}
