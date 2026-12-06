using System;
using System.Collections.Generic;
using Godot;

// Downloads emotes and keeps them, in memory and in user://emotes/, so each one is only
// downloaded once (issue #27). One of these is added by Main.
public partial class EmoteCache : Node
{
	private static readonly Logger _log = Log.For("Chat");

	private const string Folder = "user://emotes/";
	private const double TimeoutSeconds = 20;
	// How long after a failure an emote is asked for again.
	private const ulong RetryMs = 60_000;

	private static EmoteCache _instance;
	private readonly Dictionary<string, EmotePicture> _pictures = new();
	// The emotes being downloaded or failed: when they may be tried again.
	private readonly Dictionary<string, ulong> _unavailable = new();

	public override void _EnterTree()
	{
		_instance = this;
	}

	public override void _ExitTree()
	{
		_instance = null;
	}

	private EmotePicture Find(EmoteRange emote)
	{
		if (_pictures.TryGetValue(emote.Key, out EmotePicture picture))
			return picture;

		if (_unavailable.TryGetValue(emote.Key, out ulong retry) && Time.GetTicksMsec() < retry)
			return null;

		string path = Folder + emote.Key;
		if (FileAccess.FileExists(path))
		{
			picture = Read(path);
			if (picture is not null)
				return _pictures[emote.Key] = picture;

			// Broken, so it is downloaded again.
			DirAccess.RemoveAbsolute(path);
		}

		Download(emote);
		return null;
	}

	private void Download(EmoteRange emote)
	{
		// Not again until this one has failed.
		_unavailable[emote.Key] = ulong.MaxValue;
		var request = new HttpRequest { Timeout = TimeoutSeconds };
		AddChild(request);
		request.RequestCompleted += (result, code, headers, body) =>
		{
			request.QueueFree();
			if (result == (long)HttpRequest.Result.Success && code == 200)
				Keep(emote, body);
			else
				Fail(emote, $"result {(HttpRequest.Result)result}, code {code}");
		};

		Error error = request.Request(emote.Url);
		if (error != Error.Ok)
		{
			request.QueueFree();
			Fail(emote, error.ToString());
		}
	}

	private void Keep(EmoteRange emote, byte[] body)
	{
		DirAccess.MakeDirRecursiveAbsolute(Folder);
		// Written aside and then renamed, so a half written file is never read.
		string path = Folder + emote.Key;
		string aside = path + ".tmp";
		using (FileAccess file = FileAccess.Open(aside, FileAccess.ModeFlags.Write))
		{
			if (file is null || !file.StoreBuffer(body))
			{
				Fail(emote, "could not write the file");
				return;
			}
		}

		Error error = DirAccess.RenameAbsolute(aside, path);
		EmotePicture picture = error == Error.Ok ? Read(path) : null;
		if (picture is null)
		{
			Fail(emote, "not a usable picture");
			return;
		}

		_pictures[emote.Key] = picture;
		_unavailable.Remove(emote.Key);
	}

	private void Fail(EmoteRange emote, string reason)
	{
		_unavailable[emote.Key] = Time.GetTicksMsec() + RetryMs;
		_log.Warning("Could not get emote {Emote}: {Reason}", emote.Key, reason);
	}

	// Null if the file is not a readable image.
	private static EmotePicture Read(string path)
	{
		try
		{
			GifAnimation animation = GifDecoder.Decode(ProjectSettings.GlobalizePath(path), out _);
			return animation is null ? null : new EmotePicture(animation);
		}
		catch (Exception e)
		{
			_log.Warning("Could not read {Path}: {Reason}", path, e.Message);
			return null;
		}
	}

	// The emote's picture, or null while there is none: then it is downloaded, and a
	// later call gives it. Cheap enough to call every frame.
	public static EmotePicture Get(EmoteRange emote)
	{
		return _instance?.Find(emote);
	}
}
