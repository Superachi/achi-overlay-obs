using Godot;

// The name of one stored file in a widget's settings. A Godot object, so the edit
// history can change it by name (see EditHistory.SetSetting). The widget saves
// FileName under a key that LayoutCleanup knows, or the file is removed as unused.
public partial class StoredFile : RefCounted
{
	// A plain file name in the file kind's folder, or empty for none.
	public string FileName { get; set; } = "";
}
