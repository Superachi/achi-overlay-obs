using Godot;

// Keeps the login as readable text in user://twitch-auth.cfg, apart from config.cfg.
// Anyone who can read the user's files can read it: issue #32 replaces this.
public class PlainFileTokenStore : ITokenStore
{
	private static readonly Logger _log = Log.For("Twitch");

	private const string Path = "user://twitch-auth.cfg";
	private const string Section = "twitch";

	public TwitchToken Load()
	{
		var file = new ConfigFile();
		Error error = file.Load(Path);
		if (error != Error.Ok)
		{
			// A missing file just means nobody has logged in.
			if (error != Error.FileNotFound)
				_log.Error("Could not read {Path}: {Error}", Path, error);

			return null;
		}

		string access = file.GetValue(Section, "access_token", "").AsString();
		string refresh = file.GetValue(Section, "refresh_token", "").AsString();
		string scopes = file.GetValue(Section, "scopes", "").AsString();
		string userId = file.GetValue(Section, "user_id", "").AsString();
		string login = file.GetValue(Section, "login", "").AsString();
		if (access == "" || userId == "" || login == "")
			return null;

		return new TwitchToken(access, refresh, scopes.Split(' ', System.StringSplitOptions.RemoveEmptyEntries),
			userId, login);
	}

	public void Save(TwitchToken token)
	{
		var file = new ConfigFile();
		file.SetValue(Section, "access_token", token.AccessToken);
		file.SetValue(Section, "refresh_token", token.RefreshToken);
		file.SetValue(Section, "scopes", string.Join(' ', token.Scopes));
		file.SetValue(Section, "user_id", token.UserId);
		file.SetValue(Section, "login", token.Login);

		Error error = file.Save(Path);
		if (error != Error.Ok)
			_log.Error("Could not write {Path}: {Error}", Path, error);
	}

	public void Delete()
	{
		if (!FileAccess.FileExists(Path))
			return;

		Error error = DirAccess.RemoveAbsolute(Path);
		if (error != Error.Ok)
			_log.Error("Could not remove {Path}: {Error}", Path, error);
	}
}
