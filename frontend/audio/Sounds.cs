using System.Collections.Generic;
using Godot;

// Plays the sound files in user://sounds/. One of these is added by Main, and
// leaving the tree on a restart or close stops its sounds.
public partial class Sounds : Node
{
	public const string Folder = "user://sounds/";
	// How many copies of one sound may overlap. The oldest is cut off after that.
	private const int MaxVoices = 4;

	private static Sounds _instance;
	// One player per file and volume, made when first played. A player's volume
	// would change what it is already playing, so it is never changed.
	private readonly Dictionary<(string File, float Volume), AudioStreamPlayer> _players = new();
	private readonly Dictionary<string, AudioStream> _streams = new();

	public override void _EnterTree()
	{
		_instance = this;
	}

	public override void _ExitTree()
	{
		_instance = null;
	}

	// The file is a plain name within Folder. Volume is linear, 0 to 1.
	public static void Play(string file, float volume)
	{
		_instance?.PlayerFor(file, Mathf.Clamp(volume, 0, 1))?.Play();
	}

	// Null if the file can't be played. Failures are not kept, so it is tried again.
	private AudioStreamPlayer PlayerFor(string file, float volume)
	{
		if (_players.TryGetValue((file, volume), out AudioStreamPlayer player))
			return player;

		if (!_streams.TryGetValue(file, out AudioStream stream))
		{
			stream = Load(Folder + file);
			if (stream is null)
			{
				Log.Warning($"Could not play \"{Folder + file}\".");
				return null;
			}

			_streams[file] = stream;
		}

		player = new AudioStreamPlayer
		{
			Stream = stream,
			MaxPolyphony = MaxVoices,
			VolumeLinear = volume
		};
		AddChild(player);
		_players[(file, volume)] = player;
		return player;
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
}
