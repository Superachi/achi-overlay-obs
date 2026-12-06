using System;
using System.Collections.Generic;
using Godot;

// The part of EventSubSource that closes sockets and tells when the session is gone.
public partial class EventSubSource
{
	// Sockets that were told to close. A WebSocketPeer only finishes the closing handshake
	// while it is polled.
	private readonly List<WebSocketPeer> _closing = [];

	// Raised when the connection is gone, so a reader of chat can use another way meanwhile.
	// A new session follows through SessionStarted.
	public event Action SessionLost;

	// Drops the connection and connects again, for a caller that has found it unusable.
	public void Reconnect()
	{
		if (_wanted)
			DropConnection();
	}

	private void CloseSocket(WebSocketPeer socket)
	{
		if (socket is null)
			return;

		socket.Close();
		_closing.Add(socket);
		SetProcess(true);
	}

	private void PollClosing()
	{
		for (int i = _closing.Count - 1; i >= 0; i--)
		{
			_closing[i].Poll();
			if (_closing[i].GetReadyState() == WebSocketPeer.State.Closed)
				_closing.RemoveAt(i);
		}

		if (_closing.Count == 0 && _socket is null && _next is null)
			SetProcess(false);
	}

	private void ClearSession()
	{
		if (_sessionId == "")
			return;

		_sessionId = "";
		SessionLost?.Invoke();
	}
}
