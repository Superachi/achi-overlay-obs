using System;

// The settings rows of how cards enter or leave, which are the same for both.
public static class ChatMotionRows
{
	public static WidgetProperty[] Create(ChatWidget widget, WidgetActions actions,
		ChatMotion motion, string sideLabel)
	{
		const float speed = ChatMotion.MaxSpeed;
		return [
			ChatTabs.Number(widget, actions, motion, "Grow speed", ChatMotion.PropertyName.Grow,
				0, speed, 1, 0),
			new ChoiceProperty(sideLabel, Enum.GetNames<SlideSide>(), () => motion.SlideFrom,
				side => actions.SetSetting(widget, motion, ChatMotion.PropertyName.SlideFrom, side),
				Reset: (int)SlideSide.None),
			ChatTabs.Number(widget, actions, motion, "Slide distance",
				ChatMotion.PropertyName.SlideDistance, 0, ChatMotion.MaxSlideDistance, 1,
				ChatMotion.DefaultSlideDistance),
			ChatTabs.Number(widget, actions, motion, "Slide speed", ChatMotion.PropertyName.SlideSpeed,
				1, speed, 1, ChatMotion.DefaultSlideSpeed),
			ChatTabs.Number(widget, actions, motion, "Fade speed", ChatMotion.PropertyName.Fade,
				0, speed, 1, 0),
		];
	}
}
