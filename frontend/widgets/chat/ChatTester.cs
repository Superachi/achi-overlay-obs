using System;
using Godot;

// Trying a chat widget without waiting for viewers: made-up and typed messages, for
// that widget only. Nothing here is saved, so it is gone after a restart.
public partial class ChatTester : Node
{
	// Sends test messages while Interval is above 0.
	private readonly Timer _timer = new();
	private double _interval;
	private readonly OverlayWidget _widget;
	private readonly Action<ChatMessage> _receive;

	public const double MaxInterval = 10;

	// Seconds between automatic test messages, or 0 for none.
	public double Interval
	{
		get => _interval;
		set
		{
			_interval = value;
			ApplyInterval();
		}
	}

	// What was typed in the Test tab.
	public string TypedText { get; set; } = "";

	// Godot needs a constructor without parameters.
	public ChatTester() { }

	// receive takes a message as if it came from chat.
	public ChatTester(OverlayWidget widget, Action<ChatMessage> receive)
	{
		_widget = widget;
		_receive = receive;
		AddChild(_timer);
		_timer.Timeout += () =>
		{
			if (!_widget.Deleted)
				Send();
		};
	}

	public override void _Ready()
	{
		ApplyInterval();
	}

	private void ApplyInterval()
	{
		if (_interval <= 0)
			_timer.Stop();
		// Only when it changes, as starting begins the wait anew. Before we are in the
		// tree the timer can't start: _Ready comes back here.
		else if (_timer.IsInsideTree() && (_timer.IsStopped() || _timer.WaitTime != _interval))
			_timer.Start(_interval);
	}

	// A made-up message.
	public void Send()
	{
		_receive(ChatTestMessage.Create());
	}

	// The typed text, from a made-up sender. Nothing without any text.
	public void SendTyped()
	{
		if (!string.IsNullOrWhiteSpace(TypedText))
			_receive(ChatTestMessage.Create(TypedText));
	}

	// For the widget's right-click menu.
	public MenuEntry Entry() => new("Send test message", Send, Icon: Icons.Load("bug"));
}
