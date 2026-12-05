using System;

// The settings rows of how cards enter or leave, which are the same for both.
public static class ChatMotionRows
{
	public static WidgetProperty[] Create(ChatWidget widget, WidgetActions actions,
		ChatMotion motion, string sideLabel)
	{
		const float speed = ChatMotion.MaxSpeed;
		return [
			ChatRows.Number(widget, actions, motion, "Grow speed",
				"How fast a message grows in, or shrinks away. 0 turns this off.",
				ChatMotion.PropertyName.Grow, 0, speed, 1, 0),
			new ChoiceProperty(sideLabel, Enum.GetNames<SlideSide>(), () => motion.SlideFrom,
				side => actions.SetSetting(widget, motion, ChatMotion.PropertyName.SlideFrom, side),
				Reset: (int)SlideSide.None)
			{
				Tooltip = "The side a message slides in from, or out to.",
			},
			ChatRows.Number(widget, actions, motion, "Slide distance",
				"How far a message travels while sliding, in pixels.",
				ChatMotion.PropertyName.SlideDistance, 0, ChatMotion.MaxSlideDistance, 1,
				ChatMotion.DefaultSlideDistance),
			ChatRows.Number(widget, actions, motion, "Slide speed",
				"How fast a message slides. Higher is faster.", ChatMotion.PropertyName.SlideSpeed,
				1, speed, 1, ChatMotion.DefaultSlideSpeed),
			ChatRows.Number(widget, actions, motion, "Fade speed",
				"How fast a message fades in or out. 0 turns this off.", ChatMotion.PropertyName.Fade,
				0, speed, 1, 0),
		];
	}
}
