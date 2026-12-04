using Godot;

// Loads the icons in the icons folder by name.
public static class Icons
{
	public static Texture2D Load(string name)
	{
		return GD.Load<Texture2D>($"res://frontend/ui/theme/icons/{name}.svg");
	}
}
