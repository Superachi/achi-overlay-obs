using System;
using Godot;

// Makes the textures of images ready to be blurred or shrunk: with mipmaps, and with
// no dark fringes around see-through parts.
public static class ImageTextures
{
	public static ImageTexture CreateTexture(Image image)
	{
		image.Convert(Image.Format.Rgba8);
		image.GenerateMipmaps();

		int width = image.GetWidth();
		int height = image.GetHeight();
		byte[] data = image.GetData();
		ColorSeeThroughPixels(image, data);

		return ImageTexture.CreateFromImage(
			Image.CreateFromData(width, height, true, Image.Format.Rgba8, data));
	}

	// Fully see-through pixels have a colour too, often black, which would show as
	// a dark fringe once blurred. They get the colour of the same spot in the next
	// smaller mipmap, which has more of the picture around it.
	private static void ColorSeeThroughPixels(Image image, byte[] data)
	{
		// From the second smallest up, so colours travel as far as needed.
		for (int level = image.GetMipmapCount() - 1; level >= 0; level--)
		{
			int width = Math.Max(image.GetWidth() >> level, 1);
			int height = Math.Max(image.GetHeight() >> level, 1);
			int smallerWidth = Math.Max(width / 2, 1);
			int smallerHeight = Math.Max(height / 2, 1);
			int start = (int)image.GetMipmapOffset(level);
			int smallerStart = (int)image.GetMipmapOffset(level + 1);

			for (int y = 0; y < height; y++)
			{
				for (int x = 0; x < width; x++)
				{
					int pixel = start + (y * width + x) * 4;
					if (data[pixel + 3] != 0)
						continue;

					int from = smallerStart + (Math.Min(y / 2, smallerHeight - 1) * smallerWidth
						+ Math.Min(x / 2, smallerWidth - 1)) * 4;
					Array.Copy(data, from, data, pixel, 3);
				}
			}
		}
	}
}
