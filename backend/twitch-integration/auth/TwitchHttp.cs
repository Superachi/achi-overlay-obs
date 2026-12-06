using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Godot;

// What came back from a request. Sent is false when it never got an answer.
public record HttpReply(bool Sent, int Code, string Body);

// Plain web requests for the Twitch calls, with Godot's HttpRequest.
public static class TwitchHttp
{
	private const double TimeoutSeconds = 20;

	// "key=value&key=value", escaped, as Twitch's login calls expect.
	public static string Form(params (string Key, string Value)[] fields)
	{
		return string.Join('&',
			fields.Select(f => $"{Uri.EscapeDataString(f.Key)}={Uri.EscapeDataString(f.Value)}"));
	}

	// The host is a node in the tree, which the request is added to while it runs.
	public static async Task<HttpReply> Send(Node host, string url, HttpClient.Method method,
		string[] headers, string body = "")
	{
		var request = new HttpRequest { Timeout = TimeoutSeconds };
		host.AddChild(request);

		Error error = request.Request(url, headers, method, body);
		if (error != Error.Ok)
		{
			request.QueueFree();
			return new HttpReply(false, 0, error.ToString());
		}

		Variant[] done = await host.ToSignal(request, HttpRequest.SignalName.RequestCompleted);
		request.QueueFree();

		var result = (HttpRequest.Result)done[0].AsInt64();
		if (result != HttpRequest.Result.Success)
			return new HttpReply(false, 0, result.ToString());

		return new HttpReply(true, done[1].AsInt32(), Encoding.UTF8.GetString(done[3].AsByteArray()));
	}

	public static Task<HttpReply> PostForm(Node host, string url, string form)
	{
		return Send(host, url, HttpClient.Method.Post,
			["Content-Type: application/x-www-form-urlencoded"], form);
	}
}
