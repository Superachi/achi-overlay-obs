# Twitch integration

How the overlay logs in to Twitch, listens for channel events and reads chat (issue #31).
Code is in `backend/twitch-integration/`. Research behind it: [research/TwitchEvents.md](research/TwitchEvents.md).

## Pieces

```
TwitchButton (top bar) ──► TwitchAuth ──► ITokenStore (PlainFileTokenStore)
                              │ State, token, scopes
              ┌───────────────┴───────────────┐
        EventSubSource                 SwitchingChatSource ──► ChatWidget
   (one WebSocket, events)            ┌────────┴─────────┐
              │                AnonymousIrcChatSource   EventSubChatSource
     StreamEventLogger                  (no login)       (uses EventSubSource)
```

| Piece | Folder | Does |
|-------|--------|------|
| `TwitchAuth` | `auth/twitch-auth/` | Device code login, hourly token check, refresh. Says `AuthState` |
| `ITokenStore` | `auth/` | Load, save, delete the token. `PlainFileTokenStore` for now; DPAPI is issue #32 |
| `TwitchApp` | `auth/` | The public Client ID and the scopes asked for |
| `EventSubSource` | `events/event-sub-source/` | Connects while logged in, subscribes, keeps alive, reconnects |
| `EventSubTopics` | `events/` | The list of events listened for, with scope and condition |
| `StreamEventParser` | `events/stream-events/` | EventSub JSON into `FollowEvent`, `SubEvent`, `CheerEvent`... |
| `StreamEventLogger` | `events/stream-events/` | Logs each event. Nothing reacts to events yet |
| `EventSubChatSource` | `eventsub-chat/` | Chat of one channel through EventSub, as an `IChatSource` |
| `SwitchingChatSource` | `eventsub-chat/` | EventSub while logged in with the chat scope, IRC otherwise |

## Login

| State | Meaning | Top bar button |
|-------|---------|----------------|
| Disconnected | No token | Connect Twitch |
| LoggingIn | Waiting for the user to approve the code | Connecting |
| Connected | Token works | Connected as name |
| NeedsReconnect | Token expired, revoked, or lacks a scope | Reconnect Twitch (asks: Reconnect or Disconnect) |

- Token checked at start and every hour (Twitch requires it), refreshed when it runs out.
- Public-client refresh tokens last 30 days: re-login about monthly.
- A saved login without a newly added scope goes to NeedsReconnect.
- The token is never logged. It is kept in `user://twitch-auth.cfg`, not in `config.cfg`.

## Events

| Event | Type | Scope |
|-------|------|-------|
| Follow | `channel.follow` v2 | `moderator:read:followers` |
| Sub, resub, gift sub | `channel.subscribe`, `.subscription.message`, `.subscription.gift` | `channel:read:subscriptions` |
| Cheer | `channel.cheer` | `bits:read` |
| Raid (into the channel) | `channel.raid` | none |

- Subscribe within 10 s of the welcome, or Twitch closes the connection.
- `session_reconnect`: connect to the given URL, close the old one after the new welcome.
- Quiet connection (keepalive + 2 s): drop and retry with backoff.
- No replay: events during a gap are lost.

To add an event: add an `EventSubTopic`, a record in `StreamEvent.cs` and a case in `StreamEventParser`.

## Chat

- `channel.chat.message` needs `user:read:chat`; condition is the channel's ID and the token's user ID.
- Findings from testing:

| Question | Answer |
|----------|--------|
| Can a user token read any channel? | Yes, no extra scope |
| Does the sender get their own messages? | Yes |
| Banned or channel not found | Subscription refused: `SwitchingChatSource` reads that channel through IRC |

- `EventSubChatParser` builds `ChatMessage`: text from the fragments, emote positions in Unicode characters, role from `ChatRoles`.
- Other channels need a Helix users lookup (`TwitchUsers`).
- `ChatMessage.UserId` is `chatter_user_id` (EventSub) or the `user-id` tag (IRC). `TwitchUsers.AvatarUrls` asks Helix for up to 100 users' `profile_image_url`; `AvatarCache` batches those and downloads the 150x150 version (issue #89). Needs a login, no extra scope.
- Leaving a channel deletes its subscription (Helix delete by the id from the create reply).
- IRC is used whenever EventSub isn't: no login, no chat permission, no connection (also while it reconnects), or a channel Twitch won't give.
  - Refused or not found: IRC until another channel is joined or the user logs out.
  - A failed call or a token that ran out: IRC until the next connection, then EventSub again.

## Tested and not

Tested: login, reconnect, refresh, revoke, follows, chat both ways, switching, sounds.
Later: real sub, gift sub, cheer and raid; `/me`, replies, cheermotes; mod, VIP and sub roles; channel change while connected; the 403 fallback.
