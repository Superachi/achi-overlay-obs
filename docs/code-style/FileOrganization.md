# File Organization

Order of members within a class, top to bottom.

| Order | Section        | Contains                       | How to recognize                        |
|-------|----------------|--------------------------------|-----------------------------------------|
| 1     | Fields         | Fields and properties          | No parameter list                       |
| 2     | Godot methods  | Overrides of built-in methods  | `override`, `_` prefix (e.g. `_Ready`)  |
| 3     | Custom methods | Everything else                | No `_` prefix                           |

```
class
├── 1. Fields
├── 2. Godot methods     _Ready, _Process, ...
└── 3. Custom methods    SetMessage, Delete, ...
```

Within each section, private members come before public ones.

## Example

```csharp
public partial class Example : Node2D
{
	// 1. Fields
	private RichTextLabel _label;
	public float MaxWidth { get; set; }

	// 2. Godot methods
	public override void _Ready() { }
	public override void _Process(double delta) { }

	// 3. Custom methods
	private void UpdateLabel() { }
	public void SetMessage(string message) { }
	public void Delete() { }
}
```

> Private fields also use a `_` prefix. The prefix rule for ordering applies to methods only.
