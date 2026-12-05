using System.Linq;
using Godot;

// One emote's picture (issue #27). Everything showing the emote draws the same texture,
// so putting an animation's next frame in it moves all of them at once, without any
// text being laid out again.
public class EmotePicture
{
	private readonly Image[] _frames;
	// When each frame ends, in milliseconds from the start of the loop.
	private readonly ulong[] _ends;
	private readonly ImageTexture _texture;
	private int _shown;

	public EmotePicture(GifAnimation animation)
	{
		_frames = animation.Frames.Select(frame => CreateImage(animation, frame)).ToArray();
		ulong end = 0;
		_ends = animation.Frames.Select(frame => end += (ulong)frame.DurationMs).ToArray();
		_texture = ImageTexture.CreateFromImage(_frames[0]);
	}

	public Texture2D Texture => _texture;

	// Width for each pixel of height.
	public float Aspect => (float)_texture.GetWidth() / _texture.GetHeight();

	// With mipmaps, as emotes are shown smaller than they are.
	private static Image CreateImage(GifAnimation animation, GifFrame frame)
	{
		Image image = Image.CreateFromData(animation.Width, animation.Height, false,
			Image.Format.Rgba8, frame.Rgba);
		// Or the see-through pixels' colour shows as a dark fringe.
		image.FixAlphaEdges();
		image.GenerateMipmaps();
		return image;
	}

	// Puts the frame of this moment in the texture. For whoever shows it, every frame;
	// does nothing for a still emote.
	public void Animate()
	{
		if (_frames.Length < 2)
			return;

		// By the clock, so the same emote is in step everywhere.
		ulong time = Time.GetTicksMsec() % _ends[^1];
		int frame = 0;
		while (time >= _ends[frame])
			frame++;

		if (frame == _shown)
			return;

		_shown = frame;
		_texture.Update(_frames[frame]);
	}
}
