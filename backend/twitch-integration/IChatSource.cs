using System;

// Contract for anything that reads chat messages.
public interface IChatSource
{
	// Raised once for every chat message received.
	event Action<ChatMessage> MessageReceived;

	// Starts reading the chat of the given channel.
	void JoinChannel(string channel);

	// Stops reading chat.
	void Leave();
}
