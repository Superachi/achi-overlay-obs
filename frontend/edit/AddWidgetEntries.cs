using System;

// The one list of widgets that can be added, for every menu that adds them.
public static class AddWidgetEntries
{
	// Choosing a widget calls add with its type, so each caller says where the widget goes.
	public static MenuEntry[] Create(Action<string> add)
	{
		MenuEntry Add(string label, string type) => new(label, () => add(type));

		return [
			new MenuEntry("General", Children: [
				Add("Chat stream", ChatWidget.TypeId),
				Add("Clock", ClockWidget.TypeId),
				Add("Dialogue", DialogueWidget.TypeId),
				Add("Icon + label", IconLabelWidget.TypeId),
				Add("Reserved space", SpaceWidget.TypeId),
				Add("Image", StylizedRectangleWidget.ImagePresetId),
				Add("PNGTuber (Beta)", PngTuberWidget.TypeId),
				Add("Stylized rectangle", StylizedRectangleWidget.TypeId),
				Add("Window title", WindowTitleWidget.TypeId),
			]),
			new MenuEntry("Interactive", Children: [
				new MenuEntry("Word randomizer", Children: [
					Add("Flash", FlashRandomizerWidget.TypeId),
					Add("Reel", ReelRandomizerWidget.TypeId),
				]),
				Add("Word rotator", RotatorWidget.TypeId),
			]),
			// Widgets for trying out shared parts. More are added by the specs that need them.
			new MenuEntry("Testing", Children: [
				Add("Files test", FilesTestWidget.TypeId),
				Add("Letter animation test", LetterTestWidget.TypeId),
				Add("Microphone test", MicrophoneTestWidget.TypeId),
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
}
