using System.Collections.Generic;

// Messages waiting their turn, oldest first. A full one drops the oldest to make room.
// No Godot nodes, so other widgets that show one thing at a time can use it.
public class DialogueQueue<T>
{
	private readonly Queue<T> _waiting = new();

	public int Count => _waiting.Count;

	// What is waiting, the oldest first.
	public IEnumerable<T> Waiting => _waiting;

	// Gives what had to go to stay within max, oldest first.
	public List<T> Add(T item, int max)
	{
		_waiting.Enqueue(item);
		return Trim(max);
	}

	// For a max that was lowered while items were waiting.
	public List<T> Trim(int max)
	{
		var dropped = new List<T>();
		while (_waiting.Count > max)
			dropped.Add(_waiting.Dequeue());

		return dropped;
	}

	public bool TryTake(out T item) => _waiting.TryDequeue(out item);
}
