# AchiOverlayOBS

A stream overlay for OBS, as a Windows app. You place widgets on a see-through
screen and capture that in OBS.

## Download

[**Latest release**](https://github.com/Superachi/achi-overlay-obs/releases/latest):
unzip it anywhere and start `AchiOverlayOBS.exe`. The release page has the details.

## What is in it

| Widget              | Does                                           |
|---------------------|------------------------------------------------|
| Chat stream         | Shows your Twitch chat, with emotes            |
| Clock               | Shows the time                                 |
| Dialogue            | Chat one message at a time, as in an RPG       |
| Icon + label        | An image next to text, such as your socials    |
| Reserved space      | Marks where your game capture goes             |
| Image               | A picture or GIF                               |
| PNGTuber            | A picture that changes and moves with your voice |
| Stylized rectangle  | A box with colours, textures, corners and outlines |
| Word randomizer     | Picks a word, as a flash or a reel             |
| Window title        | The title of another window, such as the song playing, with optional animations |

**Window titles can show private things on stream**, such as a mail subject in your
browser. That also goes for the list of windows while you choose one.

**Microphone:** the top bar's `Microphone` button picks which microphone the overlay
listens to (one choice for the whole overlay). Only its loudness is read: your voice is
never played, recorded, saved or sent. The `Microphone test` widget (in `Testing`) shows
the level, and the `PNGTuber` widget reacts to it ([docs](docs/PngTuber.md)). The list shows your device names, so keep it closed on stream.

Layouts can be saved and switched. Connecting Twitch is optional.

## Building it yourself

Needs the .NET build of [Godot](https://godotengine.org/) (the version in
[AchiOverlayOBS.csproj](AchiOverlayOBS.csproj)) and the .NET 8 SDK.
[Releasing](docs/Releasing.md) explains how versions are published.

## Credits

Made by Achi with Godot and C#, using Claude to iterate on code and specifications.
Icons by [Font Awesome Free](https://fontawesome.com) (CC BY 4.0). Licences of
everything shipped are in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).
