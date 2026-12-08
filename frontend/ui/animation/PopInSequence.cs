using System;
using System.Linq;
using Godot;

// Pops in the slots of a scrolling list, one after another from the top.
public static class PopInSequence
{
	private const double StepSeconds = 0.04;
	// Later ones come with this one, so a long list never takes long.
	private const int LastStep = 12;

	// The delay of the one that follows, for a list that gets its slots one by one.
	public static double After(double delay) => Math.Min(delay + StepSeconds, LastStep * StepSeconds);

	public static void Play(ScrollContainer list)
	{
		PopInSlot[] slots = list.FindChildren("*", owned: false).OfType<PopInSlot>().ToArray();
		foreach (PopInSlot slot in slots)
			slot.Conceal();

		// Deferred: only after layout do we know where they are.
		Callable.From(() => Start(list, slots)).CallDeferred();
	}

	// What is scrolled past, above the view, is simply there. Not what is below it:
	// a menu that is still growing to its height would count nearly everything.
	private static void Start(ScrollContainer list, PopInSlot[] slots)
	{
		if (!GodotObject.IsInstanceValid(list))
			return;

		float top = list.GetGlobalRect().Position.Y;
		int step = 0;
		foreach (PopInSlot slot in slots)
		{
			if (list.ScrollVertical > 0 && slot.GetGlobalRect().End.Y <= top)
				slot.ShowAtOnce();
			else
				slot.PopIn(StepSeconds * Math.Min(step++, LastStep));
		}
	}
}
