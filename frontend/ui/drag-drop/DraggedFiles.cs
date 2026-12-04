using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

// Reads the paths out of what Windows says is being dragged.
public static class DraggedFiles
{
	private const short FileList = 15; // CF_HDROP
	private const uint CountOfFiles = 0xFFFFFFFF;
	private const int LongestPath = 32767;

	// Empty if there are no files on disk in it, such as when text is dragged.
	public static string[] Read(IntPtr data)
	{
		if (!OperatingSystem.IsWindows())
			return [];

		var format = new FORMATETC
		{
			cfFormat = FileList,
			dwAspect = DVASPECT.DVASPECT_CONTENT,
			lindex = -1,
			tymed = TYMED.TYMED_HGLOBAL,
		};

		try
		{
			var source = (IDataObject)Marshal.GetObjectForIUnknown(data);
			source.GetData(ref format, out STGMEDIUM medium);
			try
			{
				return Paths(medium.unionmember);
			}
			finally
			{
				ReleaseStgMedium(ref medium);
			}
		}
		catch (Exception e) when (e is COMException or InvalidCastException)
		{
			return [];
		}
	}

	private static string[] Paths(IntPtr list)
	{
		var paths = new string[DragQueryFile(list, CountOfFiles, null, 0)];
		var path = new StringBuilder(LongestPath);
		for (uint i = 0; i < paths.Length; i++)
		{
			DragQueryFile(list, i, path, path.Capacity);
			paths[i] = path.ToString();
		}

		return paths;
	}

	[DllImport("shell32.dll", EntryPoint = "DragQueryFileW", CharSet = CharSet.Unicode)]
	private static extern uint DragQueryFile(IntPtr list, uint index, StringBuilder path, int size);

	[DllImport("ole32.dll")]
	private static extern void ReleaseStgMedium(ref STGMEDIUM medium);
}
