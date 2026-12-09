using System.Net;
using System.Text;

namespace PaymentProviders.Api.Airwallex.UnitTests;

/// <summary>Records the requests and answers them.</summary>
public class StubHandler : HttpMessageHandler
{
	private readonly Func<HttpRequestMessage, HttpResponseMessage> _respond;

	public StubHandler(Func<HttpRequestMessage, HttpResponseMessage>? respond = null) =>
		_respond = respond ?? (_ => Json(HttpStatusCode.OK, "{}"));

	public List<HttpRequestMessage> Requests { get; } = new();

	/// <summary>The login requests; answered with a token unless <see cref="LoginAnswer"/> is set.</summary>
	public List<HttpRequestMessage> Logins { get; } = new();

	public Func<HttpResponseMessage>? LoginAnswer { get; set; }

	public string LoginExpiry { get; set; } = "2099-01-01T00:00:00+0000";

	public int LoginCount { get; private set; }

	public List<string> Bodies { get; } = new();

	public List<string?> ContentTypes { get; } = new();

	public static HttpResponseMessage Json(HttpStatusCode status, string json) =>
		new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

	protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request.RequestUri!.AbsolutePath.EndsWith("/authentication/login"))
		{
			Logins.Add(request);
			LoginCount++;
			return LoginAnswer?.Invoke() ?? Json(HttpStatusCode.Created, "{\"expires_at\":\"" + LoginExpiry + "\",\"token\":\"token-" + LoginCount + "\"}");
		}

		Requests.Add(request);
		Bodies.Add(request.Content == null ? "" : await request.Content.ReadAsStringAsync(cancellationToken));
		ContentTypes.Add(request.Content?.Headers.ContentType?.ToString());

		var response = _respond(request);
		response.RequestMessage ??= request;
		return response;
	}
}
