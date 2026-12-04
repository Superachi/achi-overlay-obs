using System;
using System.Linq;
using Godot;

// Pops in the slots of a scrolling list, one after another from the top.
public static class PopInSequence
{
	private const double StepSeconds = 0.04;
	// Later ones come with this one, so a long list never takes long.
	private const int LastStep = 12;

	public static void Play(ScrollContainer list)
	{
		PopInSlot[] slots = list.FindChildren("*", owned: false).OfType<PopInSlot>().ToArray();
		foreach (PopInSlot slot in slots)
			slot.Conceal();

		// Deferred: only after layout do we know which are in view.
		Callable.From(() => Start(list, slots)).CallDeferred();
	}

	// What is scrolled out of view is simply there.
	private static void Start(ScrollContainer list, PopInSlot[] slots)
	{
		if (!GodotObject.IsInstanceValid(list))
			return;

		Rect2 view = list.GetGlobalRect();
		int step = 0;
		foreach (PopInSlot slot in slots)
		{
			if (view.Intersects(slot.GetGlobalRect()))
				slot.PopIn(StepSeconds * Math.Min(step++, LastStep));
			else
				slot.ShowAtOnce();
		}
	}
}
