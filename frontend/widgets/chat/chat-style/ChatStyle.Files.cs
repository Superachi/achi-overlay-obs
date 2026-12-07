using Godot;

// The settings in the layout file.
public partial class ChatStyle
{
	// A number from 0 to 1.
	private static float LoadFraction(ConfigFile file, string section, string key, float fallback)
	{
		return Mathf.Clamp(file.GetValue(section, key, fallback).AsSingle(), 0, 1);
	}

	// The chat's text stays smaller than a TextStyle allows.
	private static void LoadText(ConfigFile file, string section, string prefix, TextStyle style)
	{
		style.Load(file, section, prefix);
		OldChatText.Load(file, section, prefix, style);
		style.Size = Mathf.Min(style.Size, MaxFontSize);
	}

	private static void SaveText(ConfigFile file, string section, string prefix, TextStyle style)
	{
		style.Save(file, section, prefix);
		OldChatText.Erase(file, section, prefix);
	}

	// Values missing from the file keep what is already here.
	public void Load(ConfigFile file, string section)
	{
		int max = file.GetValue(section, "max_messages", MaxMessages).AsInt32();
		MaxMessages = Mathf.Clamp(max, MinMessages, MostMessages);

		Card.Load(file, section, "card");
		CardPadding.Load(file, section, "card");
		SyncAnimation = file.GetValue(section, "card_sync_animation", SyncAnimation).AsBool();
		KeepNamesReadable = file.GetValue(section, "card_keep_names_readable", KeepNamesReadable).AsBool();
		NameContrast = file.GetValue(section, "card_name_contrast", NameContrast).AsColor();
		float lifetime = file.GetValue(section, "time_to_live", TimeToLive).AsSingle();
		TimeToLive = Mathf.Clamp(lifetime, 0, MaxTimeToLive);
		SmoothScrolling = file.GetValue(section, "smooth_scrolling", SmoothScrolling).AsBool();
		LeavingStaysPut = file.GetValue(section, "leaving_stays_put", LeavingStaysPut).AsBool();
		Enter.Load(file, section);
		Leave.Load(file, section);
		OldChatMotion.Load(file, section, "enter", Enter);
		OldChatMotion.Load(file, section, "leave", Leave);
		NameBeside = file.GetValue(section, "name_beside", NameBeside).AsBool();
		RoleIcon = file.GetValue(section, "role_icon", RoleIcon).AsBool();
		NameCaps = file.GetValue(section, "name_caps", NameCaps).AsBool();
		LoadText(file, section, "name", NameText);
		LoadText(file, section, "text", MessageText);
		NameLetters.Load(file, section, "name");
		WordLetters.Load(file, section, "word");
		TextNameMix = LoadFraction(file, section, "text_name_mix", TextNameMix);
		OneNameColor = file.GetValue(section, "one_name_color", OneNameColor).AsBool();
		float speed = file.GetValue(section, "typewriter_speed", TypewriterSpeed).AsSingle();
		TypewriterSpeed = Mathf.Clamp(speed, 0, MaxTypewriterSpeed);
		int untyped = file.GetValue(section, "typewriter_untyped", TypewriterUntyped).AsInt32();
		TypewriterUntyped = Mathf.Clamp(untyped, 0, (int)Untyped.Binary);
		float height = file.GetValue(section, "bob_height", BobHeight).AsSingle();
		BobHeight = Mathf.Clamp(height, 0, MaxBobHeight);
		float delay = file.GetValue(section, "bob_delay", BobDelay).AsSingle();
		BobDelay = Mathf.Clamp(delay, 0, MaxBobDelay);
		float hops = file.GetValue(section, "bob_speed", BobSpeed).AsSingle();
		BobSpeed = Mathf.Clamp(hops, 1, MaxBobSpeed);
		Emotes = file.GetValue(section, "emotes", Emotes).AsBool();
		HighlightsOn = file.GetValue(section, "highlights_on", HighlightsOn).AsBool();
		HighlightWords = file.GetValue(section, "highlight_words", HighlightWords).AsString();
		HighlightColor = file.GetValue(section, "highlight_color", HighlightColor).AsColor();
		Background.Load(file, section, "background");
		BackgroundDim = LoadFraction(file, section, "background_dim", BackgroundDim);
	}

	public void Save(ConfigFile file, string section)
	{
		file.SetValue(section, "max_messages", MaxMessages);
		Card.Save(file, section, "card");
		CardPadding.Save(file, section, "card");
		file.SetValue(section, "card_sync_animation", SyncAnimation);
		file.SetValue(section, "card_keep_names_readable", KeepNamesReadable);
		file.SetValue(section, "card_name_contrast", NameContrast);
		file.SetValue(section, "time_to_live", TimeToLive);
		file.SetValue(section, "smooth_scrolling", SmoothScrolling);
		file.SetValue(section, "leaving_stays_put", LeavingStaysPut);
		Enter.Save(file, section);
		Leave.Save(file, section);
		OldChatMotion.Erase(file, section, "enter");
		OldChatMotion.Erase(file, section, "leave");
		file.SetValue(section, "name_beside", NameBeside);
		file.SetValue(section, "role_icon", RoleIcon);
		file.SetValue(section, "name_caps", NameCaps);
		SaveText(file, section, "name", NameText);
		SaveText(file, section, "text", MessageText);
		NameLetters.Save(file, section, "name");
		WordLetters.Save(file, section, "word");
		file.SetValue(section, "text_name_mix", TextNameMix);
		file.SetValue(section, "one_name_color", OneNameColor);
		file.SetValue(section, "typewriter_speed", TypewriterSpeed);
		file.SetValue(section, "typewriter_untyped", TypewriterUntyped);
		file.SetValue(section, "bob_height", BobHeight);
		file.SetValue(section, "bob_delay", BobDelay);
		file.SetValue(section, "bob_speed", BobSpeed);
		file.SetValue(section, "emotes", Emotes);
		file.SetValue(section, "highlights_on", HighlightsOn);
		file.SetValue(section, "highlight_words", HighlightWords);
		file.SetValue(section, "highlight_color", HighlightColor);
		Background.Save(file, section, "background");
		file.SetValue(section, "background_dim", BackgroundDim);
	}
}
