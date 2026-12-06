# Research: Twitch auth for EventSub

Source: official Twitch docs, read 2026-12-06. Not a spec. **[summary]** marks facts
taken from a model-extracted summary of a truncated page: re-read before relying on them.

## What EventSub needs

| Need            | Docs say                                                                                       |
|-----------------|------------------------------------------------------------------------------------------------|
| Token type      | User access token only. App access tokens make WebSocket subscriptions fail                    |
| Scopes          | Per event type (below)                                                                         |
| Token's user    | Must match a user in the subscription's condition (below)                                      |
| Client ID       | From a registered Twitch app. Registering needs a verified email and 2FA on the account        |

## Scopes per event

| Event                    | Type                                                   | Scope                                   | Token's user must be                         |
|--------------------------|--------------------------------------------------------|-----------------------------------------|----------------------------------------------|
| Follow                   | `channel.follow` (v2)                                  | `moderator:read:followers` [summary]    | `moderator_user_id`; the broadcaster is allowed [summary] |
| Subscribe                | `channel.subscribe`                                    | `channel:read:subscriptions` [summary]  | Broadcaster [summary]                        |
| Resub message            | `channel.subscription.message`                         | `channel:read:subscriptions` [summary]  | Broadcaster [summary]                        |
| Gift sub                 | `channel.subscription.gift`                            | `channel:read:subscriptions` [summary]  | Broadcaster [summary]                        |
| Bits                     | `channel.cheer`                                        | `bits:read`                             | Broadcaster                                  |
| Raid                     | `channel.raid`                                         | none [summary]                          | Any                                          |
| Channel point redemption | `channel.channel_points_custom_reward_redemption.add`  | `channel:read:redemptions` or `channel:manage:redemptions` | Broadcaster                |
| Chat message (optional)  | `channel.chat.message`                                 | `user:read:chat`                        | The `user_id` in the condition               |

- Subscriptions that need user authorization have no cost.
- If the broadcaster logs in and grants all scopes above, one token covers every row.

## Client type

| Type         | Client secret | Refresh tokens                                  |
|--------------|---------------|-------------------------------------------------|
| Public       | None          | Expire 30 days after they are generated         |
| Confidential | Required      | Do not expire                                   |

- The docs suggest public for "a more open platform (such as windows)".
- Secrets must be treated like a password, so a shipped desktop app can't hold one.

## Getting a token without a server

| Flow             | Docs say                                                                         |
|------------------|----------------------------------------------------------------------------------|
| Device code      | Allows public and confidential clients. Meant for stand-alone devices (set-top box, game console). Examples register the app as **Public** |
| PKCE             | Names desktop apps explicitly. Needs a redirect URL (docs example: `http://localhost:3000`) |
| Implicit         | Possible without a server; PKCE is recommended instead                           |

### Device code flow

| Step | Request                                                                                              |
|------|------------------------------------------------------------------------------------------------------|
| 1    | `POST https://id.twitch.tv/oauth2/device` with `client_id`, `scopes` (plural, space-separated)       |
| 2    | Response: `device_code`, `user_code`, `verification_uri`, `expires_in`, `interval`. The user opens the URI and approves |
| 3    | `POST https://id.twitch.tv/oauth2/token` with `client_id`, `scopes`, `device_code`, `grant_type=urn:ietf:params:oauth:grant-type:device_code` |
| Wait | `400 authorization_pending` until approved                                                           |
| Done | `access_token`, `refresh_token`, `expires_in`, `scope`, `token_type`                                 |

- `device_code` is one-time use.
- The docs don't say to poll every `interval` seconds; the field is only described.

## Token lifetime and refresh

| Topic           | Docs say                                                                                         |
|-----------------|--------------------------------------------------------------------------------------------------|
| Access token    | About 4 hours (device code section). Refresh on a 401, not by `expires_in`                       |
| Refresh request | `POST https://id.twitch.tv/oauth2/token`, `grant_type=refresh_token`, `client_id`, `refresh_token` (URL-encoded). `client_secret` not needed for public clients |
| Public expiry   | "will expire 30 days after they are generated". The device code section words it as an "inactive" token with a 30 day expiry (ambiguous) |
| Single use      | A refresh token is invalid once exchanged (device code section). Store the new one               |
| Not stated      | Whether each refresh resets the 30 days                                                          |
| Invalid when    | The user changes their password or disconnects the app. A failed refresh returns 401: ask the user to log in again |
| Limit           | A refresh token can be tied to at most 50 valid access tokens                                    |
| Not refreshable | App access tokens                                                                                |

## Choice for the spec

| Option                      | User setup                    | Cost                                   |
|-----------------------------|-------------------------------|----------------------------------------|
| Public client, no server    | One approval                  | Maybe a re-login about every 30 days   |
| Confidential client + relay | One approval, no re-login     | A server you run that holds the secret |

Then pick the flow: device code (simple, docs aimed at devices) or PKCE (docs name desktop apps, needs a localhost redirect).

## Handling the token

- Never log it.
- Keep it in a per-user file, out of exported layouts and the repo.
- Always save the new refresh token after a refresh.
- Offer a disconnect that deletes the stored token.
