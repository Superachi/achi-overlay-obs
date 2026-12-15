using System.Collections.Generic;
using Godot;

// Plays the sound files in user://sounds/. One of these is added by Main, and
// leaving the tree on a restart or close stops its sounds.
public partial class Sounds : Node
{
	private static readonly Logger _log = Log.For("Audio");

	public const string Folder = "user://sounds/";
	// The audio bus of every sound, in default_bus_layout.tres.
	private const string Bus = "Sounds";
	// How many plays of all sounds together may overlap.
	private const int AllVoices = 128;

	private static Sounds _instance;
	// One player for everything: it takes a pitch and volume for each play.
	private readonly AudioStreamPlayer _player = new()
	{
		Stream = new AudioStreamPolyphonic { Polyphony = AllVoices },
		Bus = Bus
	};
	private readonly Dictionary<string, AudioStream> _streams = new();
	// Files the user was told about, so a failing one is told once.
	private readonly HashSet<string> _warned = new();
	// The plays of each sound that may still be going, oldest first.
	private readonly Dictionary<SoundSettings, List<long>> _voices = new();

	public override void _EnterTree()
	{
		_instance = this;
	}

	public override void _Ready()
	{
		AddChild(_player);
		_player.Play();
	}

	public override void _ExitTree()
	{
		_instance = null;
	}

	// Does nothing without a file.
	public static void Play(SoundSettings sound)
	{
		if (sound.FileName != "")
			_instance?.Start(sound);
	}

	// Null if there is no such file, or it is not a readable WAV or MP3.
	public static AudioStream Load(string path)
	{
		if (!FileAccess.FileExists(path))
			return null;

		return path.GetExtension().ToLowerInvariant() switch
		{
			"wav" => AudioStreamWav.LoadFromFile(path),
			"mp3" => AudioStreamMP3.LoadFromFile(path),
			_ => null
		};
	}

	private void Start(SoundSettings sound)
	{
		AudioStream stream = StreamFor(sound.FileName);
		if (stream is null)
			return;

		var playback = (AudioStreamPlaybackPolyphonic)_player.GetStreamPlayback();
		if (!_voices.TryGetValue(sound, out List<long> voices))
			_voices[sound] = voices = [];

		// Make room, forgetting those that have ended by themselves.
		voices.RemoveAll(voice => !playback.IsStreamPlaying(voice));
		while (voices.Count >= sound.MaxVoices)
		{
			playback.StopStream(voices[0]);
			voices.RemoveAt(0);
		}

		float volume = Mathf.Clamp(Vary(sound.Volume, sound.VolumeVariation), 0, 1);
		float pitch = Mathf.Clamp(Vary(sound.Pitch, sound.PitchVariation),
			SoundSettings.MinPitch, SoundSettings.MaxPitch);
		long started = playback.PlayStream(stream,
			volumeDb: Mathf.LinearToDb(Mathf.Max(volume, 0.00001f)),
			pitchScale: pitch, bus: Bus);
		if (started != AudioStreamPlaybackPolyphonic.InvalidId)
			voices.Add(started);
	}

	// Null if the file can't be played. Failures are not kept, so it is tried again.
	private AudioStream StreamFor(string file)
	{
		if (_streams.TryGetValue(file, out AudioStream stream))
			return stream;

		stream = Load(Folder + file);
		if (stream is null)
		{
			_log.Warning("Could not play \"{Path}\".", Folder + file);
			// Once per file: a sound that plays on every chat message would keep the pop-up up.
			if (_warned.Add(file))
				Notifications.Warning("Can't play the sound", $"\"{file}\" could not be read.");
		}
		else
			_streams[file] = stream;

		return stream;
	}

	private static float Vary(float value, float variation) =>
		value + (float)GD.RandRange(-variation, variation);
}
