using Godot;

// Plays frames of a sprite sheet for drawing that has no player of its own to lean on.
// Each frame lasts as long as the sheet says: a GIF's frames as the file says, a PNG's as
// long as one frame of the frames per second. The frames are only read, so several clips
// can share them, each playing at its own pace.
public class SpriteSheetClip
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

	// True if another frame is now current.
	public bool Advance(double delta, SpriteSheet sheet)
	{
		if (_frames is null || _frames.GetFrameCount(GifSprite.Animation) < 2)
			return false;

		int count = _frames.GetFrameCount(GifSprite.Animation);
		double speed = sheet.IsGif ? _frames.GetAnimationSpeed(GifSprite.Animation) * sheet.Speed : sheet.Fps;
		int before = _index;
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

		return _index != before;
	}
}
