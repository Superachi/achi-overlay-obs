using Godot;

// Says which version this is, who made the overlay, how AI was used, and whose icons
// these are.
public static class AboutModal
{
	public static void Open(Node host)
	{
		Modal modal = null;
		var ok = new ActionButton(new MenuEntry("OK", () => modal.Close()));

		modal = new Modal("About",
			$"Version {AppVersion.Describe()}\n\n" +
			"This app is designed, developed and tested by Achi.\n\n" +
            "It's made using Godot and C#.\n" +
            "I've used Claude to iterate on the code " +
			"and features, and to help write specifications.\n\n" +
			"Icons by Font Awesome Free (fontawesome.com), licensed under " +
			"CC BY 4.0, recoloured and resized.", ok);
		host.AddChild(modal);
	}
}
