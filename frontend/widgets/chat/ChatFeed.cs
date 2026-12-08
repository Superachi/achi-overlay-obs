using System;

// One widget's subscription to chat messages. Stop it when the widget leaves the tree,
// such as by loading a layout.
public class ChatFeed(Action<ChatMessage> received)
{
	// The source we listen to, so we can stop.
	private IChatSource _source;

	public void Listen(IChatSource source)
	{
		Stop();
		_source = source;
		source.MessageReceived += received;
	}

	public void Stop()
	{
		if (_source is not null)
			_source.MessageReceived -= received;

		_source = null;
	}
}
