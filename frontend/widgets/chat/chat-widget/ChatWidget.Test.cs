using Godot;

// Trying the chat without waiting for viewers: made-up and typed messages, for this
// widget only. Nothing here is saved, so it is gone after a restart.
public partial class ChatWidget
{
	public const double MaxTestInterval = 10;

	// Sends test messages while TestInterval is above 0.
	private readonly Timer _testTimer = new();
	private double _testInterval;

	// Seconds between automatic test messages, or 0 for none.
	public double TestInterval
	{
		get => _testInterval;
		set
		{
			_testInterval = value;
			ApplyTestInterval();
		}
	}

	// What was typed in the Test tab.
	public string TypedTestText { get; set; } = "";

	public override MenuEntry[] Menu(WidgetActions actions)
	{
		return [
			new MenuEntry("Send test message", SendTestMessage, Icon: Icons.Load("bug")),
			.. base.Menu(actions),
		];
	}

	private void AddTestTimer()
	{
		AddChild(_testTimer);
		_testTimer.Timeout += () =>
		{
			if (!Deleted)
				SendTestMessage();
		};
		ApplyTestInterval();
	}

	private void ApplyTestInterval()
	{
		if (_testInterval <= 0)
			_testTimer.Stop();
		// Only when it changes, as starting begins the wait anew. Before we are in the
		// tree the timer can't start: AddTestTimer comes back here.
		else if (_testTimer.IsInsideTree()
			&& (_testTimer.IsStopped() || _testTimer.WaitTime != _testInterval))
			_testTimer.Start(_testInterval);
	}

	// A made-up message.
	public void SendTestMessage()
	{
		AddMessage(ChatTestMessage.Create());
	}

	// The typed text, from a made-up sender. Nothing without any text.
	public void SendTypedTestMessage()
	{
		if (!string.IsNullOrWhiteSpace(TypedTestText))
			AddMessage(ChatTestMessage.Create(TypedTestText));
	}
}
