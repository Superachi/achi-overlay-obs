# Spec: Twitch Chat (Anonymous IRC)

Status: iteration 5 of 6 done, messages show on screen.

## Shape

```
Twitch ──> AnonymousIrcChatSource ──(IChatSource event)──> ChatOverlay ──> ChatMessageVisual
```

| Piece                    | Kind      | Job                                  |
|--------------------------|-----------|--------------------------------------|
| `ChatMessage`            | record    | Plain data: `Username`, `Text`       |
| `IChatSource`            | interface | Contract any chat reader follows     |
| `AnonymousIrcChatSource` | Node      | Implements it using anonymous IRC    |
| `IrcMessageParser`       | class     | Raw IRC line to `ChatMessage`        |
| `ChatOverlay`            | Node2D    | Listens to source, creates visuals   |

## Interface

```csharp
public interface IChatSource
{
	event Action<ChatMessage> MessageReceived;
	void JoinChannel(string channel);
	void Leave();
}
```

Not named `Connect` / `Disconnect`: those clash with `GodotObject` signal methods.

## Connection

| Setting      | Value                                    |
|--------------|------------------------------------------|
| URL          | `wss://irc-ws.chat.twitch.tv:443`        |
| Client       | Godot `WebSocketPeer`, polled in `_Process` |
| Login        | `NICK justinfan12345` (no token)         |
| Keep-alive   | Reply `PONG` to every `PING`             |
| Heartbeat    | WebSocket ping every 30 s                |
| Reconnect    | Automatic, delay 1 s doubling to 30 s    |
| Capabilities | `twitch.tv/tags`, `twitch.tv/commands`   |

## Iterations

Stop after each one for review.

| # | Build                                      | Check                                     |
|---|--------------------------------------------|-------------------------------------------|
| 1 | `ChatMessage`, `IChatSource`               | Project builds                            |
| 2 | Open WebSocket, log in anonymously         | Welcome lines appear in output            |
| 3 | Join channel, answer `PING`                | Raw chat lines appear, connection stays up |
| 4 | Parse lines, raise event                   | `name: text` is printed                   |
| 5 | `ChatOverlay` creates visuals, escape BBCode | Chat shows on screen, stacked           |
| 6 | Remove old messages                        | Screen doesn't fill up                    |

## Later

- Name colors
- Emotes
- Deletions and bans

