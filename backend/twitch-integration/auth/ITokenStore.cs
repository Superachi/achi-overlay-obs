// Where the login is kept, so a later store (issue #32: encrypted) can replace the
// plain one without changing anything else.
public interface ITokenStore
{
	// Null if nothing is kept, or it can't be read.
	TwitchToken Load();

	void Save(TwitchToken token);

	void Delete();
}
