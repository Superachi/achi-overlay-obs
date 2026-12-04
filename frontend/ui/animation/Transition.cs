using System;
using Godot;

// Animates the control it is added to, appearing and disappearing. It sets the
// control's alpha, scale and visibility. Where the control is, and which corner it
// grows from (PivotOffset), is up to the control's owner.
public partial class Transition : Node
{
	private readonly Control _target;
	private readonly TransitionStyle _style;
	// 0 is gone, 1 is fully there. Can be turned around midway.
	private readonly SmoothValue _shown;

	// Godot needs a constructor without parameters.
	public Transition() { }

	private Transition(Control target, TransitionStyle style)
	{
		_target = target;
		_style = style;
		_shown = new SmoothValue(style.Speed);
	}

	// Whether it is appearing or there, rather than going or gone.
	public bool IsShowing => _shown.Target > 0;

	// Raised each time it has fully disappeared, when the owner may free the control.
	public event Action Hidden;

	// The control starts out unseen, until Show.
	public static Transition Attach(Control target, TransitionStyle style)
	{
		var transition = new Transition(target, style);
		target.AddChild(transition);
		transition.Apply(0);
		target.Visible = false;
		// Nothing to animate until asked.
		transition.SetProcess(false);
		return transition;
	}

	public override void _Ready()
	{
		// Godot switches processing on for a node entering the tree.
		SetProcess(_shown.Current != _shown.Target);
	}

	public override void _Process(double delta)
	{
		Apply(_shown.Update(delta));

		if (_shown.Current != _shown.Target)
			return;

		SetProcess(false);

		if (_shown.Target == 0)
		{
			_target.Visible = false;
			Hidden?.Invoke();
		}
	}

	public void Show()
	{
		_target.Visible = true;
		_target.MouseBehaviorRecursive = Control.MouseBehaviorRecursiveEnum.Inherited;
		GoTo(1);
	}

	public void Hide()
	{
		// Clicks go to what is behind it while it fades.
		_target.MouseBehaviorRecursive = Control.MouseBehaviorRecursiveEnum.Disabled;
		GoTo(0);
	}

	// Asking again for where it is already heading changes nothing.
	private void GoTo(float shown)
	{
		if (_shown.Target == shown)
			return;

		_shown.Target = shown;
		SetProcess(true);
	}

	private void Apply(float shown)
	{
		if (_style.Fade)
			_target.Modulate = new Color(_target.Modulate, shown);

		_target.Scale = Vector2.One * Mathf.Lerp(_style.FromScale, 1, shown);
	}
}
