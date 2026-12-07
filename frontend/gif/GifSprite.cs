using Godot;

// Turns a decoded GIF into Godot's built-in animated sprite.
public static class GifSprite
{
	public const string Animation = "default";

	// The sprite starts playing, and loops, once it's in the scene tree.
	public static AnimatedSprite2D Create(GifAnimation gif)
	{
		// Not centered, so the top-left corner is at the widget's position.
		return new AnimatedSprite2D { SpriteFrames = CreateFrames(gif), Centered = false, Autoplay = Animation };
	}

	// One animation, with each frame as long as the GIF says.
	public static SpriteFrames CreateFrames(GifAnimation gif)
	{
		var frames = new SpriteFrames();
		// At 1 frame per second, a frame's duration is its time in seconds.
		frames.SetAnimationSpeed(Animation, 1);
		frames.SetAnimationLoop(Animation, true);

		foreach (GifFrame frame in gif.Frames)
		{
			Image image = Image.CreateFromData(gif.Width, gif.Height, false, Image.Format.Rgba8, frame.Rgba);
			frames.AddFrame(Animation, ImageTextures.CreateTexture(image), frame.DurationMs / 1000f);
		}

		return frames;
	}
}
