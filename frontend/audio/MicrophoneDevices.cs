using System;
using System.Collections.Generic;
using Godot;

// Which microphones the audio server lists.
public static class MicrophoneDevices
{
	// The connected microphones, "Default" first.
	public static string[] List()
	{
		var list = new List<string> { MicrophoneConfig.DefaultDevice };
		foreach (string name in AudioServer.GetInputDeviceList())
		{
			if (name != MicrophoneConfig.DefaultDevice)
				list.Add(name);
		}

		return [.. list];
	}

	// "Default" is always there. A name Godot doesn't list would silently open the default.
	public static bool IsConnected(string device)
	{
		return device == MicrophoneConfig.DefaultDevice
			|| Array.IndexOf(AudioServer.GetInputDeviceList(), device) >= 0;
	}
}
