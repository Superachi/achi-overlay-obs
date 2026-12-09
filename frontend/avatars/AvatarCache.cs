using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

// Whether a Twitch user's avatar can be shown: Unavailable (signed out, no avatar, failed
// for now), Loading, or Ready.
public enum AvatarState { Unavailable, Loading, Ready }

// Finds and keeps the avatars of Twitch users, in memory only (issue #89). Asking for one
// starts its lookup: the numbers asked for in a frame go to Twitch together, then each
// picture is downloaded. Only the pictures of the last Kept users are kept. One of these
// is added by Main.
public partial class AvatarCache : Node
{
	private static readonly Logger _log = Log.For("Twitch");

	private const int Kept = 100;
	private const double TimeoutSeconds = 20;
	// How long after a failure an avatar is asked for again.
	private const ulong RetryMs = 60_000;

	private static AvatarCache _instance;

	private readonly TwitchAuth _auth;
	private readonly Dictionary<string, Texture2D> _pictures = new();
	// The numbers in _pictures, the one asked for longest ago first.
	private readonly LinkedList<string> _byUse = new();
	// Asked for, with no request sent yet.
	private readonly List<string> _queued = [];
	// Asked for and not there yet.
	private readonly HashSet<string> _loading = [];
	// When a failed one may be tried again.
	private readonly Dictionary<string, ulong> _failed = new();
	private bool _looking;

	// Godot needs a constructor without parameters.
	public AvatarCache() { }

	public AvatarCache(TwitchAuth auth)
	{
		_auth = auth;
	}

	public override void _EnterTree()
	{
		_instance = this;
	}

	public override void _ExitTree()
	{
		_instance = null;
	}

	// Sends the numbers asked for since the last request, one request at a time.
	public override void _Process(double delta)
	{
		if (_looking || _queued.Count == 0 || !SignedIn)
			return;

		string[] batch = _queued.Take(TwitchUsers.MostPerRequest).ToArray();
		_queued.RemoveRange(0, batch.Length);
		Lookup(batch);
	}

	private bool SignedIn => _auth is { State: AuthState.Connected };

	// The made-up sender of a test message with an avatar: a flat white square, shown also
	// without a Twitch login.
	public const string TestUserId = "test-avatar";

	private static readonly Lazy<Texture2D> _testPicture = new(() =>
	{
		var image = Image.CreateEmpty(8, 8, false, Image.Format.Rgba8);
		image.Fill(Colors.White);
		return ImageTexture.CreateFromImage(image);
	});

	// Whether the user's avatar is there, coming, or not to be had; with the picture once
	// ready. Cheap enough to call every frame: the first call starts the lookup. Without a
	// Twitch login nothing is looked up, not even for a picture kept from before.
	public static AvatarState Check(string userId, out Texture2D picture)
	{
		picture = null;
		if (userId == TestUserId)
		{
			picture = _testPicture.Value;
			return AvatarState.Ready;
		}

		return _instance?.Find(userId, out picture) ?? AvatarState.Unavailable;
	}

	private AvatarState Find(string userId, out Texture2D picture)
	{
		picture = null;
		if (userId == TestUserId)
		{
			picture = _testPicture.Value;
			return AvatarState.Ready;
		}

		if (!SignedIn || !IsNumber(userId))
			return AvatarState.Unavailable;

		if (_pictures.TryGetValue(userId, out picture))
		{
			_byUse.Remove(userId);
			_byUse.AddLast(userId);
			return AvatarState.Ready;
		}

		if (_failed.TryGetValue(userId, out ulong retry))
		{
			if (Time.GetTicksMsec() < retry)
				return AvatarState.Unavailable;

			_failed.Remove(userId);
		}

		if (_loading.Add(userId))
			_queued.Add(userId);

		return AvatarState.Loading;
	}

	// Twitch's numbers are digits; anything else would fail the whole request.
	private static bool IsNumber(string id) => id.Length is > 0 and <= 20 && id.All(char.IsAsciiDigit);

	private async void Lookup(string[] ids)
	{
		_looking = true;
		_log.Debug("Looking up the avatars of {Count} users", ids.Length);
		(LookupResult result, Dictionary<string, string> urls) =
			await TwitchUsers.AvatarUrls(this, ids, _auth.AccessToken);
		_looking = false;

		if (result != LookupResult.Answered)
		{
			// A refused token may only be old: check it, and ask again later.
			if (result == LookupResult.Refused)
				_auth.RecheckToken();
			_log.Warning("Could not look up the avatars of {Count} users: {Reason}", ids.Length,
				result == LookupResult.Refused ? "the token was refused" : "no usable answer");
			foreach (string id in ids)
				Fail(id);
			return;
		}

		int missing = 0;
		foreach (string id in ids)
		{
			if (urls.TryGetValue(id, out string url))
			{
				Download(id, url);
				continue;
			}

			missing++;
			Fail(id);
		}

		if (missing > 0)
			_log.Warning("Twitch had no avatar for {Count} of {Total} users", missing, ids.Length);
	}

	private void Download(string id, string url)
	{
		var request = new HttpRequest { Timeout = TimeoutSeconds };
		AddChild(request);
		request.RequestCompleted += (result, code, headers, body) =>
		{
			request.QueueFree();
			if (result != (long)HttpRequest.Result.Success || code != 200)
			{
				FailWith(id, $"result {(HttpRequest.Result)result}, code {code}");
				return;
			}

			Texture2D picture = AvatarImage.Read(body);
			if (picture is null)
			{
				FailWith(id, "not a usable picture");
				return;
			}

			Keep(id, picture);
		};

		Error error = request.Request(url);
		if (error != Error.Ok)
		{
			request.QueueFree();
			FailWith(id, error.ToString());
		}
	}

	private void Keep(string id, Texture2D picture)
	{
		_loading.Remove(id);
		_pictures[id] = picture;
		_byUse.Remove(id);
		_byUse.AddLast(id);
		while (_byUse.Count > Kept)
		{
			_pictures.Remove(_byUse.First.Value);
			_byUse.RemoveFirst();
		}
	}

	private void Fail(string id)
	{
		_loading.Remove(id);
		_failed[id] = Time.GetTicksMsec() + RetryMs;
	}

	// One picture failed. Its user is not named: avatars are private to the viewer.
	private void FailWith(string id, string reason)
	{
		_log.Warning("Could not get an avatar: {Reason}", reason);
		Fail(id);
	}
}
