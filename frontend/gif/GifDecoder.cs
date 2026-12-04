using SkiaSharp;
using System;
using System.Runtime.InteropServices;

// One full picture of an animation: 4 bytes per pixel (red, green, blue, alpha).
public record GifFrame(byte[] Rgba, int DurationMs);

public record GifAnimation(int Width, int Height, GifFrame[] Frames);

// The only place that uses SkiaSharp. Has no Godot dependency.
public static class GifDecoder
{
	private const long MaxBytes = 200L * 1024 * 1024;

	// "path" is a normal file system path, not "user://".
	// Returns null and sets "error" if the file can't be used.
	public static GifAnimation Decode(string path, out string error)
	{
		error = null;
		using SKCodec codec = SKCodec.Create(path);
		if (codec == null)
		{
			error = "not a readable image";
			return null;
		}

		var info = new SKImageInfo(codec.Info.Width, codec.Info.Height, SKColorType.Rgba8888, SKAlphaType.Unpremul);
		SKCodecFrameInfo[] frameInfo = codec.FrameInfo;
		// A still image has no frame information.
		int count = Math.Max(1, frameInfo.Length);

		if ((long)info.BytesSize * count > MaxBytes)
		{
			error = "needs more than 200 MB when decoded";
			return null;
		}

		var frames = new GifFrame[count];
		for (int i = 0; i < count; i++)
		{
			// Many frames only store what changed, on top of an earlier frame.
			int required = frameInfo.Length == 0 ? -1 : frameInfo[i].RequiredFrame;
			byte[] pixels = required < 0 ? new byte[info.BytesSize] : (byte[])frames[required].Rgba.Clone();

			SKCodecResult result = ReadFrame(codec, info, pixels, i, required);
			if (result != SKCodecResult.Success)
			{
				error = $"frame {i} failed: {result}";
				return null;
			}

			int duration = frameInfo.Length == 0 ? 0 : frameInfo[i].Duration;
			// Very short delays are shown as 100 ms, as browsers do.
			frames[i] = new GifFrame(pixels, duration < 20 ? 100 : duration);
		}

		return new GifAnimation(info.Width, info.Height, frames);
	}

	private static SKCodecResult ReadFrame(SKCodec codec, SKImageInfo info, byte[] pixels, int frame, int required)
	{
		// Pinned, so the native code can write into the array.
		GCHandle handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
		try
		{
			var options = new SKCodecOptions(frame) { PriorFrame = required };
			return codec.GetPixels(info, handle.AddrOfPinnedObject(), options);
		}
		finally
		{
			handle.Free();
		}
	}
}
