using System;
using System.Globalization;

// Describes the shape of a box, such as "16:9" or "1.77:1 (≈ 16:9)".
public static class AspectRatio
{
	// How far off a common ratio may be and still be mentioned.
	private const double Tolerance = 0.02;

	private static readonly (int Width, int Height)[] Common =
		[(16, 9), (16, 10), (4, 3), (21, 9)];

	public static string Describe(int width, int height)
	{
		double ratio = (double)width / height;
		string near = "";

		foreach (var (w, h) in Common)
		{
			if (width * h == height * w)
				return $"{w}:{h}";

			if (Math.Abs(ratio / ((double)w / h) - 1) <= Tolerance)
				near = $" (≈ {w}:{h})";
		}

		return ratio.ToString("0.00", CultureInfo.InvariantCulture) + ":1" + near;
	}
}
