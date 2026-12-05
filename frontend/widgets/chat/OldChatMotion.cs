using Godot;

// Layout files from before the chat used the shared Motion had a speed per part,
// with 0 for off. These turn them into a Motion with about the same timing.
public static class OldChatMotion
{
	// A part at speed s looked done after about this many divided by s seconds.
	private const float SpeedToSeconds = 4;
	private const float DefaultSlideSpeed = 15;

	// Call after motion.Load. Does nothing for a file that already has a duration.
	public static void Load(ConfigFile file, string section, string prefix, Motion motion)
	{
		if (!file.HasSectionKey(section, $"{prefix}_grow")
			|| file.HasSectionKey(section, $"{prefix}_duration"))
			return;

		float grow = Number(file, section, $"{prefix}_grow", 0);
		float fade = Number(file, section, $"{prefix}_fade", 0);
		float slide = motion.SlideFrom == (int)SlideSide.None
			? 0 : Number(file, section, $"{prefix}_slide_speed", DefaultSlideSpeed);

		motion.Size = (int)(grow > 0 ? SizeEffect.Grow : SizeEffect.None);
		motion.Fade = fade > 0;

		// There is one duration now: that of the slowest part.
		float slowest = 0;
		foreach (float speed in new[] { grow, fade, slide })
		{
			if (speed > 0 && (slowest == 0 || speed < slowest))
				slowest = speed;
		}

		if (slowest > 0)
			motion.Duration = Mathf.Clamp(SpeedToSeconds / slowest,
				Motion.MinDuration, Motion.MaxDuration);
	}

	// The keys no Motion writes, once it has saved its own.
	public static void Erase(ConfigFile file, string section, string prefix)
	{
		foreach (string key in new[] { $"{prefix}_grow", $"{prefix}_slide_speed" })
		{
			if (file.HasSectionKey(section, key))
				file.EraseSectionKey(section, key);
		}
	}

	private static float Number(ConfigFile file, string section, string key, float fallback)
	{
		return file.GetValue(section, key, fallback).AsSingle();
	}
}
