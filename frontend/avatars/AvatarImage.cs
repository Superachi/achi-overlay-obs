using Godot;

// Turns a downloaded avatar into a texture. Twitch serves PNG or JPEG, so the kind is
// told from the first bytes, not from the address.
public static class AvatarImage
{
	// Null if the bytes are not a picture Godot can read.
	public static Texture2D Read(byte[] bytes)
	{
		var image = new Image();
		Error error = Kind(bytes) switch
		{
			"png" => image.LoadPngFromBuffer(bytes),
			"jpg" => image.LoadJpgFromBuffer(bytes),
			"webp" => image.LoadWebpFromBuffer(bytes),
			_ => Error.FileUnrecognized,
		};
		if (error != Error.Ok || image.IsEmpty())
			return null;

		// Avatars are shown smaller than they are.
		image.GenerateMipmaps();
		return ImageTexture.CreateFromImage(image);
	}

	private static string Kind(byte[] b)
	{
		if (b.Length > 8 && b[0] == 0x89 && b[1] == 'P' && b[2] == 'N' && b[3] == 'G')
			return "png";

		if (b.Length > 3 && b[0] == 0xFF && b[1] == 0xD8)
			return "jpg";

		if (b.Length > 12 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F'
			&& b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P')
			return "webp";

		return "";
	}
}
