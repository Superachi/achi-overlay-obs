using System;
using System.Collections.Generic;
using System.Threading;

// Adds a property to every line logged inside it, such as an Operation id:
//
//   using (Log.Scope("Operation", id)) { ... }
//
// Held in an AsyncLocal, so it follows the code across await and is not mixed up
// between threads.
public sealed class LogScope : IDisposable
{
	private static readonly AsyncLocal<LogScope> Current = new();

	private readonly LogScope _parent;
	private readonly string _name;
	private readonly object _value;

	internal LogScope(string name, object value)
	{
		_parent = Current.Value;
		_name = name;
		_value = value;
		Current.Value = this;
	}

	public void Dispose()
	{
		Current.Value = _parent;
	}

	// The innermost scope wins when two use the same name.
	internal static void AddTo(Dictionary<string, object> properties)
	{
		for (LogScope scope = Current.Value; scope is not null; scope = scope._parent)
			properties.TryAdd(scope._name, scope._value);
	}
}
