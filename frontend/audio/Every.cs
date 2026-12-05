// For a sound on every so manyth of a run of things, such as letters or words.
public static class Every
{
	// Counting from 0, whether going from "from" things to "to" passed the first, the
	// one "every" further on, and so on.
	public static bool Reached(int from, int to, int every)
	{
		int next = (from + every - 1) / every * every;
		return next < to;
	}
}
