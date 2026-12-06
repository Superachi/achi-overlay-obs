using System;
using Godot;

// The one list of widgets that can be added, for every menu that adds them.
public static class AddWidgetEntries
{
	// The host is any node in the game, for the modal. Choosing a widget calls
	// add with its type, so each caller says where the widget goes.
	public static MenuEntry[] Create(Node host, Action<string> add)
	{
		MenuEntry Add(string label, string type) => new(label, () => add(type));

		return [
			new MenuEntry("General", Children: [
				Add("Chat stream", ChatWidget.TypeId),
				Add("Clock", ClockWidget.TypeId),
				Add("Reserved space", SpaceWidget.TypeId),
				new MenuEntry("Image", () => ExplainImages(host)),
				Add("Image frame", ImageFrameWidget.TypeId),
				Add("Stylized rectangle", StylizedRectangleWidget.TypeId),
			]),
			new MenuEntry("Interactive", Children: [
				new MenuEntry("Word randomizer", Children: [
					Add("Flash", FlashRandomizerWidget.TypeId),
					Add("Reel", ReelRandomizerWidget.TypeId),
				]),
			]),
			// Widgets for trying out shared parts. More are added by the specs that need them.
			new MenuEntry("Testing", Children: [
				Add("Files test", FilesTestWidget.TypeId),
				Add("Letter animation test", LetterTestWidget.TypeId),
				Add("Motion test", MotionTestWidget.TypeId),
				Add("Sound test", SoundButtonWidget.TypeId),
				Add("Sprite test", SpriteTestWidget.TypeId),
				Add("State test", StateTestWidget.TypeId),
				Add("Surface test", SurfaceTestWidget.TypeId),
				Add("Text test", TextTestWidget.TypeId),
			]),
			new MenuEntry("Debug", Children: [
				Add("Application log", LogWidget.TypeId),
			]),
		];
	}

	// Images are added by dropping files, so we only say how.
	private static void ExplainImages(Node host)
	{
		Modal modal = null;
		var ok = new ActionButton(new MenuEntry("OK", () => modal.Close()));

		modal = new Modal("Add an image",
			"Drag PNG, JPG, GIF, ICO or SVG files from a folder onto the overlay " +
			"while edit mode is on.", ok);
		host.AddChild(modal);
	}
}
