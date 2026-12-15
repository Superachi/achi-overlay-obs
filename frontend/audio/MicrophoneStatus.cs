// What the microphone widgets can show instead of a level.
public enum MicrophoneStatus
{
	// Not asked for lately, so closed.
	Idle,
	Listening,
	// The chosen microphone isn't connected.
	NotFound,
	// Windows refused to open it, or there is none.
	CantOpen,
	// Open, but only exact silence for a while.
	NoSignal,
}
