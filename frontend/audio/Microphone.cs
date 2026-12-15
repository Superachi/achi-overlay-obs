using System;
using Godot;

// What the microphone widgets can show instead of a level.
public enum MicrophoneStatus
{
	// Not asked for lately, so closed.
	Idle,
	Listening,
	// The chosen microphone isn't connected.
	NotFound,
	// Windows refused to open it, or there is none.
	CantOpen,
	// Open, but only exact silence for a while.
	NoSignal,
}

// The overlay's one microphone. Only its loudness is read, straight from the audio server:
// nothing is played, recorded, saved or sent. It is open only while a widget keeps asking
// with Need(), and closes shortly after. One of these is added by Main.
// A device that is missing or refuses to open is tried again every few seconds.
public partial class Microphone : Node
{
	private static readonly Logger _log = Log.For("Microphone");

	// How long after the last Need() the microphone stays open.
	private const double KeepOpenSeconds = 0.5;
	// Between looks at the device list, and between attempts to open.
	private const double RetrySeconds = 3;
	private const double CheckSeconds = 1.5;
	// Exact silence for this long counts as no signal.
	private const double NoSignalSeconds = 3;

	private readonly AudioLevel _level = new();
	private string _device;
	private bool _open;
	private double _needLeft;
	private double _wait;
	private double _check;
	private double _silentFor;
	// Whether the current trouble was logged already, so retries stay quiet.
	private bool _troubleLogged;
	private bool _noSignalLogged;

	public static Microphone Instance { get; private set; }

	public MicrophoneStatus Status { get; private set; } = MicrophoneStatus.Idle;
	public float LevelDb => _level.LevelDb;
	public float PeakDb => _level.PeakDb;
	// The level of the latest samples, unsmoothed.
	public float RawDb => _level.RawDb;

	// The chosen microphone's name, or "Default" for what Windows uses.
	public string Device
	{
		get => _device;
		set
		{
			if (value == _device)
				return;

			_device = value;
			_log.Info("Microphone picked: {Device}", _device);
			Close();
			_wait = 0;
			_troubleLogged = false;
		}
	}

	// Godot needs a constructor without parameters.
	public Microphone() { _device = MicrophoneConfig.DefaultDevice; }

	public Microphone(string device)
	{
		_device = string.IsNullOrEmpty(device) ? MicrophoneConfig.DefaultDevice : device;
	}

	public override void _EnterTree()
	{
		Instance = this;
	}

	public override void _ExitTree()
	{
		Close();
		if (Instance == this)
			Instance = null;
	}

	// Call every frame the level is on screen.
	public void Need()
	{
		_needLeft = KeepOpenSeconds;
	}

	// The connected microphones, "Default" first.
	public static string[] Devices()
	{
		string[] all = AudioServer.GetInputDeviceList();
		var list = new System.Collections.Generic.List<string> { MicrophoneConfig.DefaultDevice };
		foreach (string name in all)
		{
			if (name != MicrophoneConfig.DefaultDevice)
				list.Add(name);
		}

		return [.. list];
	}

	public override void _Process(double delta)
	{
		_needLeft -= delta;
		if (_needLeft <= 0)
		{
			if (_open)
				Close();

			Status = MicrophoneStatus.Idle;
			_wait = 0;
			return;
		}

		if (!_open)
		{
			_wait -= delta;
			if (_wait <= 0)
				TryOpen();
			return;
		}

		Read(delta);
	}

	private void TryOpen()
	{
		if (!IsConnected())
		{
			Trouble(MicrophoneStatus.NotFound,
				() => _log.Warning("Chosen microphone not found: {Device}", _device));
			return;
		}

		AudioServer.InputDevice = _device;
		Error error = AudioServer.SetInputDeviceActive(true);
		if (error != Error.Ok)
		{
			// Otherwise later attempts do nothing.
			AudioServer.SetInputDeviceActive(false);
			Trouble(MicrophoneStatus.CantOpen,
				() => _log.Warning("Could not open microphone {Device}: {Error}", _device, error));
			return;
		}

		_open = true;
		_check = CheckSeconds;
		_silentFor = 0;
		_noSignalLogged = false;
		_level.Reset();
		Status = MicrophoneStatus.Listening;
		if (_troubleLogged)
			_log.Info("Microphone {Device} found again", _device);
		_troubleLogged = false;
		_log.Info("Microphone opened: {Device}", _device);
	}

	private void Read(double delta)
	{
		_check -= delta;
		if (_check <= 0)
		{
			_check = CheckSeconds;
			if (!IsConnected())
			{
				Close();
				Trouble(MicrophoneStatus.NotFound,
					() => _log.Warning("Microphone unplugged: {Device}", _device));
				return;
			}
		}

		int available = AudioServer.GetInputFramesAvailable();
		Vector2[] frames = available > 0 ? AudioServer.GetInputFrames(available) : [];
		_level.Add(frames, delta);

		// No frames at all counts as silence too: a device that never delivers is no signal.
		_silentFor = frames.Length > 0 && _level.HadSound ? 0 : _silentFor + delta;
		bool silent = _silentFor >= NoSignalSeconds;
		if (silent && !_noSignalLogged)
		{
			_noSignalLogged = true;
			_log.Warning("No signal from microphone {Device}", _device);
		}

		Status = silent ? MicrophoneStatus.NoSignal : MicrophoneStatus.Listening;
	}

	// "Default" is always there. A name Godot doesn't list would silently open the default.
	private bool IsConnected()
	{
		return _device == MicrophoneConfig.DefaultDevice
			|| Array.IndexOf(AudioServer.GetInputDeviceList(), _device) >= 0;
	}

	// Retries later. The line is only logged the first time, not on every retry.
	private void Trouble(MicrophoneStatus status, Action logOnce)
	{
		Status = status;
		_level.Reset();
		_wait = RetrySeconds;
		if (_troubleLogged)
			return;

		_troubleLogged = true;
		logOnce();
	}

	private void Close()
	{
		if (!_open)
			return;

		_open = false;
		AudioServer.SetInputDeviceActive(false);
		_level.Reset();
		_log.Info("Microphone closed: {Device}", _device);
	}
}
