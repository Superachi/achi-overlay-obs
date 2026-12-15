using Godot;

// Shows how loud the chosen microphone is: a bar with a peak marker, and the dB value.
// Not a real widget: the PNGTuber widget reads the same Microphone node. Asking for the
// level keeps the microphone open, so a hidden or deleted widget lets it close.
public partial class MicrophoneTestWidget : BoxWidget
{
	private readonly LevelMeter _meter = new();

	public const string TypeId = "test_microphone";
	protected override string Type => TypeId;

	public MicrophoneTestWidget() : base(300, 70) { }

	// Mirrored text would be unreadable.
	public override bool CanFlipHorizontally => false;
	public override bool CanFlipVertically => false;

	public override void _Ready()
	{
		Content.AddChild(_meter);
		_meter.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
	}

	public override void _Process(double delta)
	{
		Microphone microphone = Microphone.Instance;
		if (!IsDrawn || microphone is null)
			return;

		microphone.Need();
		_meter.Show(microphone.LevelDb, microphone.PeakDb, MessageFor(microphone.Status));
	}

	private static string MessageFor(MicrophoneStatus status)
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
