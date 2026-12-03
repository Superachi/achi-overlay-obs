using Godot;
using System;

// Reads Twitch chat over IRC without logging in to an account.
public partial class AnonymousIrcChatSource : Node, IChatSource
{
	private const string Url = "wss://irc-ws.chat.twitch.tv:443";
	// Twitch accepts "justinfan" followed by digits as an anonymous user.
	private const string Nickname = "justinfan12345";
	// Seconds between reconnect attempts. The delay doubles up to the maximum.
	private const double FirstReconnectDelay = 1;
	private const double MaxReconnectDelay = 30;

	private readonly WebSocketPeer _socket = new();
	private string _channel = "";
	private bool _loggedIn;
	private bool _stayConnected; // False once Leave is called.
	private double _reconnectDelay = FirstReconnectDelay;
	private double _timeUntilReconnect; // Above 0 while waiting to reconnect.

	// Raised once for every chat message received.
	public event Action<ChatMessage> MessageReceived;

	public override void _Process(double delta)
	{
		if (_timeUntilReconnect > 0)
		{
			_timeUntilReconnect -= delta;
			if (_timeUntilReconnect <= 0)
				Connect();
			return;
		}

		// A WebSocketPeer only sends and receives when polled.
		_socket.Poll();
		WebSocketPeer.State state = _socket.GetReadyState();

		if (state == WebSocketPeer.State.Open && !_loggedIn)
			LogIn();

		while (_socket.GetAvailablePacketCount() > 0)
			ReadPacket();

		if (state == WebSocketPeer.State.Closed)
		{
			Log.Info($"Twitch connection closed (code {_socket.GetCloseCode()}).");

			if (_stayConnected)
				ScheduleReconnect();
			else
				SetProcess(false);
		}
	}

	private void Connect()
	{
		_timeUntilReconnect = 0;
		_loggedIn = false;

		Error error = _socket.ConnectToUrl(Url);
		if (error != Error.Ok)
		{
			Log.Error($"Could not connect to Twitch: {error}");
			ScheduleReconnect();
		}
	}

	private void ScheduleReconnect()
	{
		Log.Info($"Reconnecting to Twitch in {_reconnectDelay} s.");
		_timeUntilReconnect = _reconnectDelay;
		_reconnectDelay = Math.Min(_reconnectDelay * 2, MaxReconnectDelay);
	}

	private void LogIn()
	{
		_socket.SendText("CAP REQ :twitch.tv/tags twitch.tv/commands");
		_socket.SendText($"NICK {Nickname}");
		_loggedIn = true;

		if (_channel == "")
			Log.Warning("No Twitch channel set in user://config.cfg.");
		else
			_socket.SendText($"JOIN #{_channel}");
	}

	// One packet can hold several IRC lines.
	private void ReadPacket()
	{
		string packet = _socket.GetPacket().GetStringFromUtf8();

		foreach (string line in packet.Split("\r\n", StringSplitOptions.RemoveEmptyEntries))
			HandleLine(line);
	}

	private void HandleLine(string line)
	{
		// Twitch disconnects clients that don't answer with the same payload.
		//   Twitch:  PING :tmi.twitch.tv
		//   Us:      PONG :tmi.twitch.tv
		if (line.StartsWith("PING"))
			_socket.SendText("PONG" + line.Substring("PING".Length));

		// "001" is Twitch's welcome: the connection works, so start over with a short delay.
		if (line.StartsWith(":tmi.twitch.tv 001 "))
			_reconnectDelay = FirstReconnectDelay;

		ChatMessage message = IrcMessageParser.Parse(line);
		if (message != null)
			MessageReceived?.Invoke(message);
		else
			Log.Info(line);
	}

	public void JoinChannel(string channel)
	{
		// IRC channel names are lowercase and get their "#" when joining.
		_channel = channel.Trim().TrimStart('#').ToLowerInvariant();
		_stayConnected = true;
		_reconnectDelay = FirstReconnectDelay;

		SetProcess(true);
		Connect();
	}

	public void Leave()
	{
		_stayConnected = false;
		_timeUntilReconnect = 0;
		_socket.Close();
	}
}
