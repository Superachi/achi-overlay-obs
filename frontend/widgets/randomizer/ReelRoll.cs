using System;

// Where a reel is over time: it slows down evenly from one position to a stop at
// another, counted in words. With a hold, it also catches at each tick, a word reaching
// the middle: it stays there a moment, then catches up before the next one.
public static class ReelRoll
{
	// hold is in seconds. It takes at most half the time to the next tick, so fast words
	// still move.
	public static double Position(double from, int last, double duration, double time,
		double hold)
	{
		if (time >= duration)
			return last;

		double left = 1 - time / duration;
		double position = from + (last - from) * (1 - left * left);
		int tick = (int)Math.Floor(position);
		// A restarted spin begins between two words, with no tick to hold on.
		if (hold <= 0 || tick < from)
			return position;

		double at = TimeAt(from, last, duration, tick);
		double gap = TimeAt(from, last, duration, tick + 1) - at;
		double held = Math.Min(hold, gap / 2);
		// The rest of the gap covers the whole of it, faster.
		double moved = Math.Max(0, time - at - held) * gap / (gap - held);
		left = 1 - (at + moved) / duration;
		// Never short of the tick through rounding, or it would count a frame late.
		return Math.Max(tick, from + (last - from) * (1 - left * left));
	}

	// When the reel without a hold reaches a position.
	private static double TimeAt(double from, int last, double duration, int position)
	{
		return duration * (1 - Math.Sqrt(Math.Max(0, (last - position) / (last - from))));
	}
}
