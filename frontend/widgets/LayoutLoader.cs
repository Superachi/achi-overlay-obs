using Godot;
using System.Collections.Generic;

// Creates the widgets listed in the autosave (see LayoutFiles), one per section.
public static class LayoutLoader
{
	private static readonly Logger _log = Log.For("Layout");

	public static string Path => LayoutFiles.AutosavePath;

	// New kinds of widget are added here.
	private static OverlayWidget Create(string type)
	{
		return type switch
		{
			ChatWidget.TypeId => new ChatWidget(),
			ClockWidget.TypeId => new ClockWidget(),
			DialogueWidget.TypeId => new DialogueWidget(),
			IconLabelWidget.TypeId => new IconLabelWidget(),
			LogWidget.TypeId => new LogWidget(),
			PngTuberWidget.TypeId => new PngTuberWidget(),
			FlashRandomizerWidget.TypeId => new FlashRandomizerWidget(),
			ReelRandomizerWidget.TypeId => new ReelRandomizerWidget(),
			RotatorWidget.TypeId => new RotatorWidget(),
			SoundButtonWidget.TypeId => new SoundButtonWidget(),
			SpaceWidget.TypeId => new SpaceWidget(),
			WindowTitleWidget.TypeId => new WindowTitleWidget(),
			StylizedRectangleWidget.TypeId => new StylizedRectangleWidget(),
			StylizedRectangleWidget.ImagePresetId => StylizedRectangleWidget.ForImage(),
			FilesTestWidget.TypeId => new FilesTestWidget(),
			SurfaceTestWidget.TypeId => new SurfaceTestWidget(),
			TextTestWidget.TypeId => new TextTestWidget(),
			MotionTestWidget.TypeId => new MotionTestWidget(),
			LetterTestWidget.TypeId => new LetterTestWidget(),
			SpriteTestWidget.TypeId => new SpriteTestWidget(),
			StateTestWidget.TypeId => new StateTestWidget(),
			MicrophoneTestWidget.TypeId => new MicrophoneTestWidget(),
			_ => null
		};
	}

	// Used on first run: writes a layout with only the chat.
	private const string DefaultChatId = "chat_stream_1";

	private static List<OverlayWidget> CreateDefault()
	{
		var chat = new ChatWidget { Name = DefaultChatId };
		var file = new ConfigFile();
		chat.Save(file);

		Error error = file.Save(Path);
		if (error != Error.Ok)
			_log.Error("Could not create {Path}: {Error}", Path, error);

		return new List<OverlayWidget> { chat };
	}

	// The widgets still need to be added to the scene tree.
	public static List<OverlayWidget> Load()
	{
		var file = new ConfigFile();
		Error error = file.Load(Path);

		if (error == Error.FileNotFound)
			return CreateDefault();

		if (error != Error.Ok)
		{
			// The file is left alone, so a typo doesn't lose the layout.
			_log.Error("Could not read {Path}: {Error}. Using the default layout.", Path, error);
			return new List<OverlayWidget> { new ChatWidget { Name = DefaultChatId } };
		}

		var widgets = new List<OverlayWidget>();
		foreach (string section in file.GetSections())
		{
			// A hand-written section may lack "type": [chat] is then a chat.
			string type = file.GetValue(section, "type", section).AsString();
			if (type == OldTextureRectangle.TypeId)
			{
				OldTextureRectangle.Convert(file, section);
				type = StylizedRectangleWidget.TypeId;
			}

			OverlayWidget widget = Create(type);

			if (widget == null)
			{
				_log.Warning("Skipped [{Section}] in {Path}: unknown type \"{Type}\".", section, Path, type);
				continue;
			}

			widget.Name = section;
			widget.Load(file);
			widgets.Add(widget);
		}

		WidgetState.Restore(widgets);
		return widgets;
	}

	// A widget of this type with default settings, under a new id.
	// It still needs to be added to the scene tree and saved.
	public static OverlayWidget New(string type)
	{
		OverlayWidget widget = Create(type);
		widget.Name = NextId(IdPrefix(type));
		return widget;
	}

	// New widgets of these types are named after what the menu calls them. Their
	// type, saved with them, stays, and so do the ids of widgets made before.
	private static string IdPrefix(string type)
	{
		return type switch
		{
			ChatWidget.TypeId => "chat_stream",
			SpaceWidget.TypeId => "reserved_space",
			SoundButtonWidget.TypeId => "sound_test",
			LogWidget.TypeId => "application_log",
			StylizedRectangleWidget.ImagePresetId => StylizedRectangleWidget.ImageIdPrefix,
			_ => type,
		};
	}

	// A new widget of the same kind with the same settings, under a new id.
	// It still needs to be added to the scene tree and saved.
	public static OverlayWidget Copy(OverlayWidget original)
	{
		// Through a file object, so each kind's own settings come along.
		var saved = new ConfigFile();
		original.Save(saved);

		string section = original.Name;
		string type = saved.GetValue(section, "type").AsString();
		// A copy of an "Image" is one too, though they are saved as stylized rectangles.
		bool image = type == StylizedRectangleWidget.TypeId
			&& section.StartsWith($"{StylizedRectangleWidget.ImageIdPrefix}_");
		string id = NextId(image ? StylizedRectangleWidget.ImageIdPrefix : IdPrefix(type));

		var renamed = new ConfigFile();
		foreach (string key in saved.GetSectionKeys(section))
			renamed.SetValue(id, key, saved.GetValue(section, key));

		OverlayWidget copy = Create(type);
		copy.Name = id;
		copy.Load(renamed);
		return copy;
	}

	// The first free id such as "image_1", counting skipped sections
	// and ids that still have state as taken.
	public static string NextId(string prefix)
	{
		var file = new ConfigFile();
		file.Load(Path);

		int number = 1;
		while (file.HasSection($"{prefix}_{number}") || WidgetState.Has($"{prefix}_{number}"))
			number++;

		return $"{prefix}_{number}";
	}

	// Adds or updates one widget's section, keeping the others.
	public static void SaveWidget(OverlayWidget widget)
	{
		var file = new ConfigFile();
		Error error = file.Load(Path);

		// Don't overwrite a file we couldn't read.
		if (error == Error.Ok || error == Error.FileNotFound)
		{
			widget.Save(file);
			error = file.Save(Path);
		}

		if (error != Error.Ok)
			_log.Error("Could not save [{Widget}] to {Path}: {Error}", widget.Name, Path, error);
	}
}
