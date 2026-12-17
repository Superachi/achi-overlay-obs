using Godot;

// Plays frames of a sprite sheet for drawing that has no player of its own to lean on.
// Each frame lasts as long as the sheet says: a GIF's frames as the file says, a PNG's as
// long as one frame of the frames per second. The frames are only read, so several clips
// can share them, each playing at its own pace, or in step with each other.
public class SpriteSheetClip
{
	private SpriteFrames _frames;
	private int _index;
	private double _time;

	// The frame to show now, or null with nothing to play.
	public Texture2D Current => _frames?.GetFrameTexture(GifSprite.Animation, Shown);

	// A frame to hold still on, or -1 to play. A number past the last frame holds the last.
	public int Pinned { get; set; } = -1;

	private int Shown => _frames is null || Pinned < 0
		? _index
		: Mathf.Min(Pinned, _frames.GetFrameCount(GifSprite.Animation) - 1);

	// Starts over on other frames, or on none.
	public void Set(SpriteFrames frames)
	{
		_frames = frames;
		_index = 0;
		_time = 0;
	}

	// True if another frame is now current. In step, the frame follows the time the app has
	// run instead of when this clip started, so every clip of the frames shows the same.
	public bool Advance(double delta, SpriteSheet sheet, bool inStep = false)
	{
		if (_frames is null || Pinned >= 0 || _frames.GetFrameCount(GifSprite.Animation) < 2)
			return false;

		int count = _frames.GetFrameCount(GifSprite.Animation);
		double speed = sheet.IsGif ? _frames.GetAnimationSpeed(GifSprite.Animation) * sheet.Speed : sheet.Fps;
		int before = _index;
		if (inStep)
		{
			double loop = 0;
			for (int frame = 0; frame < count; frame++)
				loop += _frames.GetFrameDuration(GifSprite.Animation, frame) / speed;

			// From the first frame, as far into the loop as the time says.
			_index = 0;
			_time = Time.GetTicksMsec() / 1000.0 % loop;
		}
		else
		{
			_time += delta;
		}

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
