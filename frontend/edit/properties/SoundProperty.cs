using System;

// A sound among a widget's properties: drop or browse for a WAV or MP3, and play it.
// SetFile is given the name of the stored copy, or empty for none, and has to go
// through the edit history. Cleanup only keeps the keys it knows: see LayoutCleanup.
public record SoundProperty(string Label, SoundSettings Sound, Action<string> SetFile,
	LinkedWindow Configure = null)
	: FileProperty(Label, ["wav", "mp3"], () => Sound.FileName,
		source => CopyAndSet(source, SetFile),
		() => SetFile(""),
		"Drag a sound here",
		() => Sounds.Play(Sound),
		Configure)
{
	private static readonly Logger _log = Log.For("Audio");

	// A file that can't be played is not copied, and the old sound stays.
	private static void CopyAndSet(string source, Action<string> set)
	{
		if (Sounds.Load(source) is null)
		{
			// The file name only: the folder may have the user's name in it.
			string name = System.IO.Path.GetFileName(source);
			_log.Warning("\"{File}\" is not a readable WAV or MP3.", name);
			Notifications.Warning("Can't read the sound",
				$"\"{name}\" is not a readable WAV or MP3. The old sound stays.");
			return;
		}

		string fileName = FileStore.CopyIn(source, Sounds.Folder);
		if (fileName is not null)
			set(fileName);
	}
}
