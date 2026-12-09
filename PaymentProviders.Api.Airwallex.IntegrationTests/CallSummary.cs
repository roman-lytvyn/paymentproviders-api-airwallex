namespace PaymentProviders.Api.Airwallex.IntegrationTests;

/// <summary>Prints every call the run made with the status it got, so a run shows which endpoints the key could use.</summary>
[SetUpFixture]
public class CallSummary
{
	[OneTimeTearDown]
	public void Print()
	{
		foreach (var call in EndpointRecorder.Calls)
			TestContext.Progress.WriteLine($"{call.Status} {call.Method} {call.Path}");
	}
}
