// Wraps a value that must never be written: it shows as *** and is never stored.
// Made with Log.Secret(value).
public sealed class LogSecret
{
	public const string Mask = "***";

	public override string ToString() => Mask;
}
