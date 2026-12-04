using Godot;

// A message's text, with the sender's name in front of it when the two go side by side.
public partial class ChatText : RichTextLabel
{
	public ChatText()
	{
		ThemeTypeVariation = "ChatText";
		FitContent = true;
		ScrollActive = false;
		SizeFlagsHorizontal = SizeFlags.ExpandFill;
	}

	// Added as plain text: what viewers type must not be read as BBCode.
	// A null name leaves the name out. Only call once in the tree.
	public void ShowMessage(string text, string name = null, Color nameColor = default)
	{
		Clear();

		if (name is not null)
		{
			// Looks like the name above the text does.
			PushFont(GetThemeFont("font", "ChatName"), GetThemeFontSize("font_size", "ChatName"));
			PushColor(nameColor);
			AddText(name.ToUpper());
			Pop();
			Pop();
			AddText(" ");
		}

		AddText(text);
	}
}
