using System;

// A window of another program, as it was when read. Program is its process name, such
// as "Spotify". The title can be private: never log or save it.
public record WindowInfo(IntPtr Handle, int ProcessId, string Program, string Title);
