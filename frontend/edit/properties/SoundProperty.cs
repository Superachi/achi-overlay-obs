using System;

// A sound among a widget's properties: drop or browse for a WAV or MP3, and play it.
// Set is given the name of the stored copy, or empty for none, and has to go through
// the edit history. Cleanup only keeps sounds saved in the layout under the key "sound".
public record SoundProperty(string Label, Func<string> Get, Action<string> Set, Func<float> Volume)
	: FileProperty(Label, ["wav", "mp3"], Get,
		source => CopyAndSet(source, Set),
		() => Set(""),
		"Drag a sound here",
		() => PlayChosen(Get(), Volume()))
{
	// A file that can't be played is not copied, and the old sound stays.
	private static void CopyAndSet(string source, Action<string> set)
	{
		if (Sounds.Load(source) is null)
		{
			Log.Warning($"\"{source}\" is not a readable WAV or MP3.");
			return;
		}

		string fileName = FileStore.CopyIn(source, Sounds.Folder);
		if (fileName is not null)
			set(fileName);
	}

	private static void PlayChosen(string file, float volume)
	{
		if (file != "")
			Sounds.Play(file, volume);
	}
}
