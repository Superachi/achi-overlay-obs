using System;
using Godot;

// Blurs the node that draws an image. Its textures have to come from here, as
// the blur needs their mipmaps.
public class ImageBlur
{
	private const string BlurShader = "res://frontend/widgets/image_blur.gdshader";

	// Each image needs its own.
	private readonly ShaderMaterial _material = new() { Shader = GD.Load<Shader>(BlurShader) };

	// Without blur the node is left as Godot draws it, as sharp as can be.
	public void Apply(CanvasItem node, float radius)
	{
		_material.SetShaderParameter("blur", radius);
		node.Material = radius > 0 ? _material : null;
		node.TextureFilter = radius > 0
			? CanvasItem.TextureFilterEnum.LinearWithMipmaps
			: CanvasItem.TextureFilterEnum.ParentNode;
	}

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
