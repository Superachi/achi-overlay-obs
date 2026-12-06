// What happened on the channel, read from an EventSub notification (issue #31).
// Describe() is the one line to show in the log.
public abstract record StreamEvent
{
	public abstract string Describe();

	// Describe() without the viewer's message, which is chat: only Debug may log that.
	public virtual string DescribeWithoutMessage() => Describe();

	// Twitch gives tiers as "1000", "2000" and "3000".
	protected static string TierName(string tier) => tier switch
	{
		"1000" => "Tier 1",
		"2000" => "Tier 2",
		"3000" => "Tier 3",
		_ => $"tier {tier}",
	};

	protected static string MessageLength(string message) =>
		message == "" ? "" : $", message of {message.Length} characters";

	protected static string Quoted(string message) =>
		message == "" ? "" : $" \"{message}\"";
}

public record FollowEvent(string User) : StreamEvent
{
	public override string Describe() => $"follow: {User}";
}

public record SubEvent(string User, string Tier, bool IsGift) : StreamEvent
{
	public override string Describe() =>
		$"sub: {User} {TierName(Tier)}{(IsGift ? " (gift)" : "")}";
}

public record ResubEvent(string User, string Tier, int CumulativeMonths, string Message) : StreamEvent
{
	public override string Describe() =>
		$"resub: {User} {TierName(Tier)}, {CumulativeMonths} months{Quoted(Message)}";

	public override string DescribeWithoutMessage() =>
		$"resub: {User} {TierName(Tier)}, {CumulativeMonths} months{MessageLength(Message)}";
}

public record GiftSubEvent(string User, string Tier, int Total) : StreamEvent
{
	public override string Describe() => $"gift sub: {User} gave {Total} x {TierName(Tier)}";
}

public record CheerEvent(string User, int Bits, string Message) : StreamEvent
{
	public override string Describe() => $"cheer: {User} {Bits} bits{Quoted(Message)}";

	public override string DescribeWithoutMessage() =>
		$"cheer: {User} {Bits} bits{MessageLength(Message)}";
}

public record RaidEvent(string From, int Viewers) : StreamEvent
{
	public override string Describe() => $"raid: {From} with {Viewers} viewers";
}
