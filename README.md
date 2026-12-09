# Airwallex API client for .NET

[![pipeline status](https://img.shields.io/gitlab/pipeline-status/payments%2Fapi%2Fairwallex?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/airwallex/-/pipelines)
[![coverage](https://img.shields.io/gitlab/pipeline-coverage/payments%2Fapi%2Fairwallex?gitlab_url=https%3A%2F%2Fgit.lytvyn.org&branch=main)](https://git.lytvyn.org/payments/api/airwallex/-/pipelines)
[![endpoints](https://img.shields.io/endpoint?url=https%3A%2F%2Fgit.lytvyn.org%2Fapi%2Fv4%2Fprojects%2Fpayments%252Fapi%252Fairwallex%2Fjobs%2Fartifacts%2Fmain%2Fraw%2FTestResults%2Fendpoints.json%3Fjob%3Dintegration-tests)](https://git.lytvyn.org/payments/api/airwallex/-/jobs/artifacts/main/raw/TestResults/endpoints.txt?job=integration-tests)
[![NuGet version](https://img.shields.io/nuget/v/PaymentProviders.Api.Airwallex)](https://www.nuget.org/packages/PaymentProviders.Api.Airwallex)
[![NuGet downloads](https://img.shields.io/nuget/dt/PaymentProviders.Api.Airwallex)](https://www.nuget.org/packages/PaymentProviders.Api.Airwallex)
[![license: MIT](https://img.shields.io/badge/license-MIT-blue)](https://git.lytvyn.org/payments/api/airwallex/-/blob/main/LICENSE)

A typed client for the [Airwallex API](https://www.airwallex.com/docs/api): payment intents, payment methods,
refunds and payment links, billing, payouts, transfers, beneficiaries, global accounts, issuing and webhooks.

- **Login handled.** The client logs in with your API key, keeps the access token and renews it before it expires.
- **No exceptions for API errors.** Every call returns a response that holds either the result or Airwallex's error.
- **Runs almost anywhere.** Targets `netstandard2.0` and `net10.0`.

## Installation

```shell
dotnet add package PaymentProviders.Api.Airwallex
```

## Quick start

Create an API key in the Airwallex web app ([demo](https://demo.airwallex.com/app/developer/api-keys), [live](https://www.airwallex.com/app/developer/api-keys); Developer > API keys). It has a client id and an API key. Create a payment
intent:

```csharp
using PaymentProviders.Api.Airwallex;
using PaymentProviders.Api.Airwallex.Models;

var airwallex = AirwallexApiClient.Create(clientId, apiKey);

var created = await airwallex.PaymentIntents.CreateAsync(new PaymentIntentsCreateRequest
{
    RequestId = Guid.NewGuid().ToString(),
    MerchantOrderId = "order-1001",
    Amount = 20m,
    Currency = AirwallexCurrencies.Eur
});

if (created.IsSuccess)
    Console.WriteLine(created.Value!.ClientSecret);
```

The sandbox is the default environment; pass `AirwallexEnvironment.Production` as the third argument to move real money.
Create the client once and share it.

## Common tasks

### Get a payment intent

```csharp
var found = await airwallex.PaymentIntents.GetAsync("payment-intent-id");
```

### Capture or cancel a payment intent

```csharp
var captured = await airwallex.PaymentIntents.CaptureAsync("payment-intent-id", new PaymentIntentsCaptureRequest
{
    RequestId = Guid.NewGuid().ToString(),
    Amount = 20m
});
```

### Refund a payment

```csharp
var refund = await airwallex.Refunds.CreateAsync(new RefundsCreateRequest
{
    RequestId = Guid.NewGuid().ToString(),
    PaymentIntentId = "payment-intent-id",
    Amount = 5m
});
```

### List payment intents page by page

```csharp
var page = await airwallex.PaymentIntents.ListAsync(new PaymentIntentsListOptions { PageNum = 0, PageSize = 50, Status = PaymentIntentStatus.Succeeded });
```

### Read the wallet balances

```csharp
var balances = await airwallex.Balances.ListCurrentAsync();
```

### Act for a connected account

Platforms call the API on behalf of a connected account with `x-on-behalf-of`:

```csharp
var found = await airwallex.PaymentIntents.GetAsync("payment-intent-id", new AirwallexRequestOptions { OnBehalfOf = "acct_connected" });
```

To make every call as one account, set `LoginAs` in the settings.

### Look up the issuer of a card

```csharp
var issuers = await airwallex.PaymentAcceptanceReferenceData.LookupBinAsync("411111");
```

### Upload a file

Files go to a separate address, `files.airwallex.com` (`files.sandbox.airwallex.com` in the sandbox); the client picks it:

```csharp
await using var stream = File.OpenRead("id.pdf");

var uploaded = await airwallex.Files.UploadAsync(new AirwallexFile(stream, "id.pdf"), notes: "front");
```

## Handling responses

Calls return `AirwallexResponse<T>`; calls that answer without a body return `AirwallexResponse`.

| Member | Meaning |
|---|---|
| `IsSuccess` | `true` when Airwallex accepted the request |
| `StatusCode` | HTTP status code of the answer |
| `Value` | the answer, `null` when the call failed |
| `Error` | what Airwallex reported (`Code`, `Message`, `Source`, `Details`), `null` when the call succeeded |

```csharp
var response = await airwallex.PaymentIntents.CreateAsync(request);

if (!response.IsSuccess)
    Console.WriteLine($"{response.StatusCode}: {response.Error!.Code} {response.Error.Source} {response.Error.Message}");
```

If the login fails, for example because the key is wrong, the answer of the login is the answer of the call.

## Repeating a call safely

Operations that create a resource take a `RequestId` in the body. Airwallex treats a second request with the same
`RequestId` as a repeat of the first, so a call that timed out can be sent again without creating the resource twice.

## Cancellation and client settings

Every call takes an optional `CancellationToken`:

```csharp
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));

var found = await airwallex.PaymentIntents.GetAsync("payment-intent-id", cancellationToken: timeout.Token);
```

The environment, the API version and the request timeout are settings. The third argument of the constructor takes your
own `HttpMessageHandler`, for example for a proxy:

```csharp
var client = new AirwallexApiClient(new AirwallexApiSettings
{
    ClientId = clientId,
    ApiKey = apiKey,
    Environment = AirwallexEnvironment.Production,
    ApiVersion = "2020-04-30",
    Timeout = TimeSpan.FromSeconds(30)
}, innerHandler: new HttpClientHandler { Proxy = proxy });
```

`ApiVersion` is sent as `x-api-version`; `AirwallexRequestOptions.ApiVersion` sets it for one call.

## Webhooks

Create the notification URL in the Airwallex web app ([demo](https://demo.airwallex.com/app/developer/webhooks), [live](https://www.airwallex.com/app/developer/webhooks); Developer > Webhooks) and keep its secret. Airwallex sends the
timestamp in milliseconds in `x-timestamp` and in `x-signature` the hexadecimal HMAC-SHA256 of the timestamp followed by the
raw body, keyed with the secret:

```csharp
using PaymentProviders.Api.Airwallex.Webhooks;

var verifier = new AirwallexWebhookVerifier(webhookSecret);

app.MapPost("/airwallex/webhooks", async (HttpRequest request) =>
{
    using var reader = new StreamReader(request.Body);
    var body = await reader.ReadToEndAsync();

    if (!verifier.Verify(request.Headers["x-timestamp"], request.Headers["x-signature"], body, TimeSpan.FromMinutes(5), DateTimeOffset.UtcNow))
        return Results.Unauthorized();

    var webhook = AirwallexWebhookVerifier.Parse(body);
    // queue it and handle it later; ignore an event id you have already handled

    return Results.Ok();
});
```

Verify the body exactly as received: a body that is parsed and written again no longer matches the signature. The tolerance
for the timestamp is yours to choose. Respond with `200 OK` at once; Airwallex sends the event again when it gets any other
answer or none. The resource that caused the event is `webhook.Object`, in the shape of its Retrieve call.
`airwallex.Webhooks` creates and lists the notification URLs through the API.

## Logging

Implement [`IApiLogger`](https://git.lytvyn.org/payments/api/core/-/blob/main/PaymentProviders.Api.Core/IApiLogger.cs)
to see every request and response:

```csharp
using PaymentProviders.Api.Core;

public class ConsoleApiLogger : IApiLogger
{
    public Task LogAsync(ApiLogItem item)
    {
        Console.WriteLine($"{item.Request?.Method} {item.Request?.Uri} -> {(int?)item.Response?.StatusCode} in {item.Duration.TotalMilliseconds:F0} ms");
        return Task.CompletedTask;
    }
}
```

```csharp
var airwallex = new AirwallexApiClient(settings, new ConsoleApiLogger());
```

> **Careful:** headers and bodies contain your API key, your access token and your customers' data. Do not write them to logs as they are.

## Running the tests

The unit tests need no Airwallex account:

```
dotnet test PaymentProviders.Api.Airwallex.UnitTests
```

## License

[MIT](LICENSE)
