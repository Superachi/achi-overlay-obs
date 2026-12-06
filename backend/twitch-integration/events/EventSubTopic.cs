using System;
using System.Collections.Generic;

// One kind of event to listen for: what Twitch calls it, the permission it needs, and the
// condition that says whose channel it is about. Condition is given the logged-in user's ID.
public record EventSubTopic(string Type, string Version, string Scope,
	Func<string, Dictionary<string, string>> Condition);

// The events of the logged-in user's own channel (issue #31).
public static class EventSubTopics
{
	public static readonly EventSubTopic[] Events =
	[
		// Follows need a moderator's token, and the broadcaster counts as one.
		new("channel.follow", "2", "moderator:read:followers", id => new()
		{
			["broadcaster_user_id"] = id,
			["moderator_user_id"] = id,
		}),
		new("channel.subscribe", "1", "channel:read:subscriptions", Broadcaster),
		new("channel.subscription.message", "1", "channel:read:subscriptions", Broadcaster),
		new("channel.subscription.gift", "1", "channel:read:subscriptions", Broadcaster),
		new("channel.cheer", "1", "bits:read", Broadcaster),
		// Raids into the channel. The other direction would be "from_".
		new("channel.raid", "1", "", id => new() { ["to_broadcaster_user_id"] = id }),
	];

	private static Dictionary<string, string> Broadcaster(string id)
	{
		return new() { ["broadcaster_user_id"] = id };
	}
}
