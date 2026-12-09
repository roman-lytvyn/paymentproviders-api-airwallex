using System.Net;
using PaymentProviders.Api.Airwallex.Models;

namespace PaymentProviders.Api.Airwallex.UnitTests;

public class RequestTests
{
	[Test]
	public async Task SendsTheRequestOptionsAsHeaders()
	{
		var stub = new StubHandler();

		await stub.Client().PaymentIntents.ListAsync(null, new AirwallexRequestOptions { OnBehalfOf = "acct_2", ApiVersion = "2024-02-22" });

		var request = stub.Requests.Single();
		Assert.That(request.Headers.GetValues("x-on-behalf-of").Single(), Is.EqualTo("acct_2"));
		Assert.That(request.Headers.GetValues("x-api-version").Single(), Is.EqualTo("2024-02-22"));
	}

	[Test]
	public async Task LookupBinSendsThePanHeader()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.OK, "[{\"card_brand\":\"visa\",\"issuer_name\":\"An Issuer\"}]"));

		var response = await stub.Client().PaymentAcceptanceReferenceData.LookupBinAsync("411111");

		var request = stub.Requests.Single();
		Assert.That(request.RequestUri!.AbsolutePath, Is.EqualTo("/api/v1/pa/reference/bin/lookup"));
		Assert.That(request.Headers.GetValues("x-pan").Single(), Is.EqualTo("411111"));
		Assert.That(response.Value!.Single().CardBrand, Is.EqualTo("visa"));
	}

	[Test]
	public async Task UploadGoesToTheFilesAddress()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.Created, "{\"file_id\":\"file_1\",\"filename\":\"id.pdf\",\"size\":3}"));
		var file = new AirwallexFile(new MemoryStream(new byte[] { 1, 2, 3 }), "id.pdf");

		var response = await stub.Client().Files.UploadAsync(file, "front", "identity");

		var request = stub.Requests.Single();
		Assert.That(request.RequestUri!.ToString(), Is.EqualTo("https://files.sandbox.airwallex.com/api/v1/files/upload"));
		Assert.That(request.Headers.Authorization!.Parameter, Is.EqualTo("token-1"));
		Assert.That(stub.ContentTypes.Single(), Does.StartWith("multipart/form-data"));
		Assert.That(stub.Bodies.Single(), Does.Contain("name=notes").And.Contain("front").And.Contain("name=purpose").And.Contain("name=file"));
		Assert.That(response.Value!.FileId, Is.EqualTo("file_1"));
	}

	[Test]
	public async Task ReadsTheError()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadRequest, "{\"code\":\"validation_error\",\"message\":\"amount is required\",\"source\":\"amount\"}"));

		var response = await stub.Client().PaymentIntents.ListAsync();

		Assert.That(response.IsSuccess, Is.False);
		Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
		Assert.That(response.Error!.Code, Is.EqualTo("validation_error"));
		Assert.That(response.Error.Source, Is.EqualTo("amount"));
		Assert.That(response.Error.ToString(), Is.EqualTo("validation_error amount amount is required"));
	}

	[Test]
	public async Task AnUnreadableErrorKeepsTheBody()
	{
		var stub = new StubHandler(_ => StubHandler.Json(HttpStatusCode.BadGateway, "<html>oops</html>"));

		var response = await stub.Client().PaymentIntents.ListAsync();

		Assert.That(response.Error!.Message, Is.EqualTo("<html>oops</html>"));
		Assert.That(response.Error.Code, Is.Null);
	}
}
