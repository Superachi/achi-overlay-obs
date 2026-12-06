// Twitch's badge names as a ChatRole, the same whether chat came by IRC or EventSub.
public static class ChatRoles
{
	public static ChatRole FromBadge(string setId) => setId switch
	{
		"broadcaster" => ChatRole.Broadcaster,
		"moderator" => ChatRole.Moderator,
		"vip" => ChatRole.Vip,
		// A channel's first subscribers get "founder" instead of "subscriber".
		"subscriber" or "founder" => ChatRole.Subscriber,
		_ => ChatRole.None,
	};
}
