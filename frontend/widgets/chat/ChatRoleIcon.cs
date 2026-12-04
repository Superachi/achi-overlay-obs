using Godot;

// The icon of the sender's role. Hidden for ordinary viewers.
public partial class ChatRoleIcon : TextureRect
{
	private readonly ChatRole _role;

	// Godot needs a constructor without parameters.
	public ChatRoleIcon() { }

	public ChatRoleIcon(ChatRole role)
	{
		_role = role;
		ThemeTypeVariation = "ChatIcon";
		Visible = role != ChatRole.None;
		StretchMode = StretchModeEnum.KeepCentered;
		SizeFlagsVertical = SizeFlags.ShrinkCenter;

		if (Visible)
			Texture = Icons.Load(IconName(role));
	}

	// The theme's colours are only known once in the tree.
	public override void _Ready()
	{
		// The icons are white, so this gives them their colour.
		if (Visible)
			SelfModulate = GetThemeColor(_role.ToString().ToLowerInvariant());
	}

	private static string IconName(ChatRole role)
	{
		return role switch
		{
			ChatRole.Broadcaster => "video",
			ChatRole.Moderator => "shield-halved",
			ChatRole.Vip => "gem",
			_ => "star",
		};
	}
}
