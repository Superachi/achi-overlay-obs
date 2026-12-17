using System;
using System.Collections.Generic;
using Godot;

// A picture that reacts to your voice (issue #102): one image while you are quiet, another
// while you speak, with motion that follows the volume and a short motion as it flips.
// Reads the one Microphone node, so it follows the top bar's choice. Docs: docs/PngTuber.md.
//
// The controls nest so motions don't fight, and the widget itself is never animated:
//   Content > transition (AccentPlayer) > voice (VoiceMotion) > flip holder > pictures
public partial class PngTuberWidget : BoxWidget, IImageDropTarget
{
	private static readonly Logger _log = Log.For("Image");

	// The frames the eyes picture must have: open, then closed.
	private const int EyeFrames = 2;

	private readonly VoiceLevel _level = new();
	private readonly BlinkTimer _blink = new();
	private readonly NineSlicePlaceholder _placeholder = new();
	private readonly Label _note = new()
	{
		AutowrapMode = TextServer.AutowrapMode.WordSmart,
		HorizontalAlignment = HorizontalAlignment.Center,
		MouseFilter = MouseFilterEnum.Ignore,
		Visible = false,
	};
	// Warnings already given, so a file or cutting is only reported once.
	private readonly HashSet<string> _warned = [];
	private Control _transition;
	private Control _voice;
	private FlipHolder _flipper;
	private Surface _idleSurface;
	private Surface _speakingSurface;
	private Surface _eyesSurface;
	private AccentPlayer _startPlayer;
	private AccentPlayer _stopPlayer;
	private VoiceMotion _motion;
	private bool _wasDrawn = true;

	public const string TypeId = "pngtuber";
	protected override string Type => TypeId;

	public PngTuberStyle Style { get; } = new();

	// The picture while quiet, while speaking, and the eyes drawn over both: two frames, open
	// then closed. Each fills the box, stretched, as the Image widget does.
	public TextureStyle Idle { get; } = NewPicture();
	public TextureStyle Speaking { get; } = NewPicture();
	public TextureStyle Eyes { get; } = NewPicture();

	// The short motions as speaking starts and stops.
	public AccentStyle StartAccent { get; } = new("accent_start");
	public AccentStyle StopAccent { get; } = new("accent_stop");

	// Where the voice comes from: the status and unsmoothed level of the microphone. Another
	// source can be set, such as a test that feeds levels without a microphone.
	public Func<(MicrophoneStatus Status, float RawDb)> LevelSource { get; set; } = ReadMicrophone;

	public PngTuberWidget() : base(300, 300) { }

	private static TextureStyle NewPicture() => new() { Fit = TextureStyle.Stretch };

	public override void _Ready()
	{
		_transition = Layer(Content);
		_voice = Layer(_transition);
		_flipper = new FlipHolder();
		_voice.AddChild(_flipper);
		_flipper.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

		_idleSurface = Picture(Idle);
		_speakingSurface = Picture(Speaking);
		_eyesSurface = Picture(Eyes);

		Content.AddChild(_placeholder);
		Content.AddChild(_note);
		_note.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomWide);
		_note.GrowVertical = Control.GrowDirection.Begin;

		_motion = new VoiceMotion(_voice, Style);
		_startPlayer = new AccentPlayer(_transition, StartAccent);
		_stopPlayer = new AccentPlayer(_transition, StopAccent);
		AddChild(_startPlayer);
		AddChild(_stopPlayer);
		ApplyFlip();
	}

	private static Control Layer(Control parent)
	{
		var layer = new Control { MouseFilter = MouseFilterEnum.Ignore };
		parent.AddChild(layer);
		layer.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		return layer;
	}

	// A surface for one picture, which has to be there from the start so it never loads late.
	private Surface Picture(TextureStyle picture)
	{
		var surface = new Surface(new SurfaceStyle()) { Picture = picture };
		_flipper.AddChild(surface);
		surface.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
		return surface;
	}

	public override void _Process(double delta)
	{
		_placeholder.Empty = _idleSurface.PictureMissing && _speakingSurface.PictureMissing;
		// Drops go through a locked widget, unless it is selected.
		_placeholder.TakesDrops = !IsLocked || IsSelected;
		LogMissingPictures();

		// Hidden: at rest, and the microphone isn't asked for.
		if (!IsDrawn)
		{
			if (_wasDrawn)
				Rest();

			_wasDrawn = false;
			ShowNote(MicrophoneStatus.Idle, false);
			return;
		}

		_wasDrawn = true;
		(MicrophoneStatus status, float rawDb) = LevelSource();
		Listen(status, rawDb, delta);
		ShowSpeaking();

		float amount = Style.MotionSize == PngTuberStyle.Fixed
			? (_level.Speaking ? 1 : 0)
			: _level.Amount;
		float kick = Style.MotionSize == PngTuberStyle.Fixed ? 1 : _level.KickAmount;
		_motion.Update(delta, amount, _level.Kicked, kick, Style.PivotPoint(Size));
		bool eyesFit = UpdateEyes(delta);
		ShowNote(status, Style.Blink && !eyesFit);
	}

	private static (MicrophoneStatus, float) ReadMicrophone()
	{
		Microphone microphone = Microphone.Instance;
		if (microphone is null)
			return (MicrophoneStatus.Idle, AudioLevel.Floor);

		microphone.Need();
		return (microphone.Status, microphone.RawDb);
	}

	// Feeds the level, if the microphone gives one, and plays the transition on a change.
	private void Listen(MicrophoneStatus status, float rawDb, double delta)
	{
		bool wasSpeaking = _level.Speaking;
		_level.ThresholdDb = Style.ThresholdDb;
		_level.AttackMs = Style.AttackMs;
		_level.ReleaseMs = Style.ReleaseMs;
		_level.FullDb = Style.FullMotionDb;
		if (status == MicrophoneStatus.Listening)
			_level.Add(rawDb, delta);
		else
			_level.Reset();

		if (_level.Speaking != wasSpeaking)
			PlayTransition(_level.Speaking);
	}

	// A new transition replaces one that is running.
	private void PlayTransition(bool starting)
	{
		AccentPlayer next = starting ? _startPlayer : _stopPlayer;
		(starting ? _stopPlayer : _startPlayer).Stop();
		next.Play(Style.PivotPoint(Size));
	}

	// Both pictures stay loaded and only their visibility flips. With no speaking picture the
	// idle one stays.
	private void ShowSpeaking()
	{
		bool speaking = _level.Speaking && !_speakingSurface.PictureMissing;
		_speakingSurface.Visible = speaking;
		_idleSurface.Visible = !speaking;
	}

	// Opens and closes the eyes. True if there are eyes to show: Blink is on, and the picture
	// has exactly two frames. Anything else shows none and doesn't blink.
	private bool UpdateEyes(double delta)
	{
		int frames = _eyesSurface.PictureFrameCount;
		bool fits = Style.Blink && frames == EyeFrames;
		_eyesSurface.Visible = fits;
		if (Style.Blink && frames > 0 && frames != EyeFrames && _warned.Add($"{Eyes.FileName}|{frames}"))
			_log.Warning("Eyes picture \"{File}\" has {Frames} frames, and needs exactly 2: no eyes, no blinking",
				Eyes.FileName, frames);

		bool closed = fits && _blink.Update(delta, Style.BlinkMin, Style.BlinkMax,
			Style.BlinkMs / 1000, _startPlayer.IsPlaying || _stopPlayer.IsPlaying);
		if (!fits)
			_blink.Reset();

		Eyes.PinnedFrame = closed ? 1 : 0;
		return fits;
	}

	// The picture of a file that is gone: nothing shows, and the log says so, once.
	private void LogMissingPictures()
	{
		foreach ((Surface surface, TextureStyle style) in new[]
			{ (_idleSurface, Idle), (_speakingSurface, Speaking), (_eyesSurface, Eyes) })
		{
			if (surface is not null && style.FileName != "" && surface.PictureBroken
				&& _warned.Add($"missing|{style.FileName}"))
				_log.Warning("Image \"{File}\" is missing or can't be read: nothing is shown for it",
					style.FileName);
		}
	}

	private void Rest()
	{
		_motion.Reset();
		_startPlayer.Stop();
		_stopPlayer.Stop();
		_level.Reset();
	}

	// Edit mode only: what is wrong, so a silent widget doesn't look broken.
	private void ShowNote(MicrophoneStatus status, bool eyesProblem)
	{
		var lines = new List<string>();
		string message = MicrophoneMessages.For(status);
		if (message != "")
			lines.Add(message);
		if (eyesProblem)
			lines.Add("Eyes needs exactly 2 frames");

		_note.Visible = EditMode.Editing && lines.Count > 0;
		if (_note.Visible)
			_note.Text = string.Join("\n", lines);
	}

	// Mirrors the pictures, not the motion: the pivot stays where it is in the box.
	protected override void ApplyFlip() => _flipper?.Mirror(FlipH, FlipV);

	public override ConfigTab[] ConfigTabs(WidgetActions actions) => PngTuberTabs.Create(this, actions);

	public override void Load(ConfigFile file)
	{
		base.Load(file);
		Style.Load(file, Name);
		Idle.Load(file, Name, "pngtuber_idle");
		Speaking.Load(file, Name, "pngtuber_speaking");
		Eyes.Load(file, Name, "pngtuber_eyes");
		StartAccent.Load(file, Name);
		StopAccent.Load(file, Name);
	}

	public override void Save(ConfigFile file)
	{
		base.Save(file);
		Style.Save(file, Name);
		Idle.Save(file, Name, "pngtuber_idle");
		Speaking.Save(file, Name, "pngtuber_speaking");
		Eyes.Save(file, Name, "pngtuber_eyes");
		StartAccent.Save(file, Name);
		StopAccent.Save(file, Name);
	}
}
