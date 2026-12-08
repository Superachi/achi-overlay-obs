using System;
using Godot;

// Reads a still picture from a file into an Image. Animated GIFs are not here:
// see GifDecoder. A new format is added here and to ImageContent.Extensions.
public static class ImageLoader
{
	private static readonly Logger _log = Log.For("Image");

	// The longest side an SVG is rasterised at, unless asked otherwise, so it stays
	// reasonably sharp when the widget is scaled up.
	private const int SvgLongestSide = 1024;

	// Null if the file is not a readable picture of a format we know.
	// Size is the picture's own, which for an SVG differs from the Image's.
	// svgSide is the longest side to rasterise an SVG at, 0 for the usual one.
	public static Image Load(string path, out Vector2 size, int svgSide = 0)
	{
		size = Vector2.Zero;
		Image image = path.GetExtension().ToLowerInvariant() switch
		{
			"png" or "jpg" or "jpeg" => Image.LoadFromFile(path),
			"svg" => LoadSvg(path, svgSide > 0 ? svgSide : SvgLongestSide, out size),
			"ico" => LoadIco(path),
			_ => null
		};

		if (image == null || image.IsEmpty())
			return null;

		if (size == Vector2.Zero)
			size = image.GetSize();
		return image;
	}

	private static Image LoadSvg(string path, int longestSide, out Vector2 size)
	{
		size = Vector2.Zero;
		byte[] bytes = FileAccess.GetFileAsBytes(path);
		if (bytes is null || bytes.Length == 0)
			return null;

		// Once at its own size, to know how far it has to be scaled.
		var probe = new Image();
		if (probe.LoadSvgFromBuffer(bytes) != Error.Ok || probe.IsEmpty())
			return null;

		size = probe.GetSize();
		float scale = longestSide / Math.Max(size.X, size.Y);
		var image = new Image();
		return image.LoadSvgFromBuffer(bytes, scale) == Error.Ok ? image : null;
	}

	// SkiaSharp picks the largest picture in the file.
	private static Image LoadIco(string path)
	{
		// SkiaSharp doesn't understand "user://" paths.
		GifAnimation ico = GifDecoder.Decode(ProjectSettings.GlobalizePath(path), out string error);
		if (ico == null)
		{
			// The file name only: a dropped file arrives with its full path.
			_log.Warning("Could not decode \"{File}\": {Reason}.", path.GetFile(), error);
			return null;
		}

		return Image.CreateFromData(ico.Width, ico.Height, false, Image.Format.Rgba8,
			ico.Frames[0].Rgba);
	}
}
