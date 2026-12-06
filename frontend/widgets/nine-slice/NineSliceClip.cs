using Godot;

// Plays the frames of a sprite sheet for a NineSlice, which has no player of its own to
// lean on. Each frame lasts as long as the sheet says: a GIF's frames as the file says,
// a PNG's as long as one frame per second of the frames per second.
public class NineSliceClip(SpriteSheet sheet)
{
	private SpriteFrames _frames;
	private int _index;
	private double _time;

	// The frame to show now, or null with nothing to play.
	public Texture2D Current => _frames?.GetFrameTexture(GifSprite.Animation, _index);

	// Starts over on other frames, or on none.
	public void Set(SpriteFrames frames)
	{
		_frames = frames;
		_index = 0;
		_time = 0;
	}

	public void Advance(double delta)
	{
		if (_frames is null || _frames.GetFrameCount(GifSprite.Animation) < 2)
			return;

		int count = _frames.GetFrameCount(GifSprite.Animation);
		if (!sheet.IsGif && _frames.GetAnimationSpeed(GifSprite.Animation) != sheet.Fps)
			_frames.SetAnimationSpeed(GifSprite.Animation, sheet.Fps);

		double speed = _frames.GetAnimationSpeed(GifSprite.Animation) * (sheet.IsGif ? sheet.Speed : 1);
		_time += delta;

		// A long frame, or a slow computer, can skip frames; the loop ends as time runs out.
		for (int guard = 0; guard < count; guard++)
		{
			double duration = _frames.GetFrameDuration(GifSprite.Animation, _index) / speed;
			if (_time < duration)
				break;

			_time -= duration;
			_index = (_index + 1) % count;
		}
	}
}
