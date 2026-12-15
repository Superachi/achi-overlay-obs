# Notifications

Tell the user something without blocking the screen. Spec: [#55](https://github.com/Superachi/achi-overlay-obs/issues/55).

## Pop-up or modal

| Use                | When                                                    |
|--------------------|---------------------------------------------------------|
| `Notifications`    | A status or warning that needs no answer: a failure, a hint, "connect first" |
| `Modal.Confirm` or a choice modal | A question that must be answered first: delete, restart, close, Twitch login |

Always `Log` the cause too: the log is for developers, the notification for the user.

## Using it

```csharp
Notifications.Info("Use my channel", "Connect Twitch first.");
Notifications.Warning("Can't save the layout", problem);
Notifications.Error("Twitch", "...", new NotificationAction("Reconnect", () => ...));
```

Safe to call from any thread. The action button runs on the main thread.

## Behaviour

| Part | Detail |
|------|--------|
| Pop-up | Bottom right of the free area (above the top bar when it is at the bottom). At most 3; the oldest goes to the list |
| Timer | Info 5 s, warnings and errors 10 s. Waits while the mouse is on it or a modal is open |
| Closed with ✕ or its button | Not listed: the user has seen it |
| Left alone | Fades out and is collected in the bell's list (newest 50, not kept after a restart) |
| Identical title and message | One entry with a count; the timer restarts |
| "Show pop-ups" off | Nothing pops up; everything goes to the list. Saved in `config.cfg` under `[notifications]` |

## Parts

| Part | Where |
|------|-------|
| `Notifications`, `Notification` | `backend/notifications/`: the list, unread count and events. No UI |
| `ToastStack`, `Toast` | `frontend/ui/notifications/`: the pop-ups, on layer 10 (above the top bar, below modals) |
| `BellButton`, `NotificationsPanel` | `frontend/ui/notifications/`: the top bar's bell and its list |
| `NoticeInfo`, `NoticeWarning`, `NoticeError` | `theme.tres`: the box of a notification, with the colour of its level |

Pop-ups stop clicks: `Toast.Covers` is checked where `FloatingPanel.Covers` is, for dropped files.
Log category: `Notify`.
