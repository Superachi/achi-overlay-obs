using System;
using Godot;

// Asks for a new name for a saved layout. A name that is refused is told inside the
// box, which stays open, so it can be corrected instead of typed again.
public static class RenameLayoutModal
{
	// The host is any node in the game. onRenamed is called after the layout was renamed.
	public static void Open(Node host, string slot, Action onRenamed)
	{
		var box = new LineEdit { Text = slot };
		var problem = new Label
		{
			AutowrapMode = TextServer.AutowrapMode.WordSmart,
			Modulate = new Color(1, 0.5f, 0.5f),
			Visible = false,
		};
		var content = new VBoxContainer();
		content.AddChild(box);
		content.AddChild(problem);

		Modal modal = null;
		var cancel = new ActionButton(new MenuEntry("Cancel", () => modal.Close()));
		var rename = new ActionButton(new MenuEntry("Rename", Go));
		modal = new Modal("Rename layout", content, cancel, rename);
		host.AddChild(modal);
		box.CallDeferred(Control.MethodName.GrabFocus);
		box.TextSubmitted += _ => Go();

		void Go()
		{
			string message = LayoutSlots.Rename(slot, box.Text.Trim());
			if (message is not null)
			{
				problem.Text = message;
				problem.Visible = true;
				return;
			}

			modal.Close();
			onRenamed();
		}
	}
}
