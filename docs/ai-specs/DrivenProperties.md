# Spec: Driven Properties

Status: draft, for later. Not agreed, nothing built.

Let a metric drive a widget's property, set up by linking an output to an input on its own screen.
Example: the more chat messages come in, the more the background image blurs.
Builds on [WidgetEffects.md](WidgetEffects.md).

## Idea

```
Source (output)            Link                        Target (input)
chat messages per minute ──> 0..60 becomes 0..20 ──> image_1: Blur
```

| Part   | What it is                      | Examples                                  |
|--------|---------------------------------|-------------------------------------------|
| Source | A number that changes over time | Messages per minute                       |
| Link   | Turns that number into another  | Input range, output range, smoothing      |
| Target | A number on a widget            | Blur, dim, transparency, scale, width     |

## Likely behaviour

| Topic          | Suggestion                                                      |
|----------------|-----------------------------------------------------------------|
| Saved value    | A link never overwrites it; removing the link brings it back    |
| Out of range   | Clamped to the target's own limits                              |
| Sudden changes | Smoothed, as `SmoothValue` does                                 |
| Edit history   | Adding, changing and removing a link can be undone; driven values are not recorded |
| Properties row | Shows that the value is driven                                  |
| Deleted widget | Its links are inactive, and return on undo                      |

## Linking screen

| Option                    | Note                                                          |
|---------------------------|---------------------------------------------------------------|
| List of rows              | Source, ranges, target; simplest                              |
| `GraphEdit` and `GraphNode` | Built into Godot, drag lines between ports; marked experimental |

## Open questions

| Question                                        | Suggestion                              |
|-------------------------------------------------|-----------------------------------------|
| List or graph?                                  | List first                              |
| Which sources first?                            | Messages per minute                     |
| Several links on one target?                    | One                                     |
| Can a target also be a source (chains)?         | Not at first                            |
| Only numbers, or also events and on/off values? | Only numbers                            |
| Where are links saved?                          | Their own file next to `layout.cfg`     |
