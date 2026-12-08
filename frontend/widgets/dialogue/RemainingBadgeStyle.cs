using Godot;

// What the badge with the messages remaining shows.
public enum RemainingShown { Off, Waiting, WaitingOfTotal }

// The settings of that badge. A Godot object, so the edit history can change its
// properties by name.
public partial class RemainingBadgeStyle : RefCounted
{
	public const int DefaultTextSize = 14;

	private int _shown;

	// A RemainingShown.
	public int Shown
	{
		get => _shown;
		set => _shown = Mathf.Clamp(value, 0, (int)RemainingShown.WaitingOfTotal);
	}

	public TextStyle Text { get; } = NewText();
	public RectangleStyle Box { get; } = NewBox();

	public static TextStyle NewText() => new(DefaultTextSize) { Bold = true };

	public static RectangleStyle NewBox() =>
		new(new SurfaceStyle { Color = Color.FromHtml("#3A3A3F"), Radius = 8 });

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		Shown = file.GetValue(section, "badge_shown", Shown).AsInt32();
		Text.Load(file, section, "badge_text");
		Box.Load(file, section, "badge_box");
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, "badge_shown", Shown);
		Text.Save(file, section, "badge_text");
		Box.Save(file, section, "badge_box");
	}
}
