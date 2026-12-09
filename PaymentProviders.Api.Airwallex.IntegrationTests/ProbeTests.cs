using System.Reflection;

namespace PaymentProviders.Api.Airwallex.IntegrationTests;

/// <summary>
/// Calls every operation of the client that the other tests do not reach with a placeholder id and an empty request,
/// so each route, its query and its body binding are exercised and Airwallex's answer is parsed into the error model.
/// The sandbox account has no objects with these ids, so a refusal is the expected outcome.
/// </summary>
public class ProbeTests : TestsBase
{
	private const string MissingId = "00000000-0000-4000-8000-000000000000";

	private static IEnumerable<TestCaseData> Operations()
	{
		var client = typeof(AirwallexApiClient);
		foreach (var service in client.GetProperties(BindingFlags.Public | BindingFlags.Instance))
		{
			if (service.PropertyType.Namespace != "PaymentProviders.Api.Airwallex.Services")
				continue;
			foreach (var method in service.PropertyType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
			{
				if (!typeof(Task).IsAssignableFrom(method.ReturnType) || Arguments(method) == null)
					continue;
				yield return new TestCaseData(service.Name, method.Name, service, method).SetName($"{service.Name}.{method.Name}");
			}
		}
	}

	[TestCaseSource(nameof(Operations))]
	public async Task Operation_AnswersWithPlaceholderData(string serviceName, string methodName, PropertyInfo service, MethodInfo method)
	{
		var task = (Task)method.Invoke(service.GetValue(Client), Arguments(method)!)!;
		await task;
		var response = (AirwallexResponse)task.GetType().GetProperty("Result")!.GetValue(task)!;
		TestContext.Out.WriteLine(Describe(response));

		// Anything the server answered with is fine; what must not happen is a transport failure or an unparsed error.
		Assert.That((int)response.StatusCode, Is.GreaterThan(0), $"{serviceName}.{methodName}");
		if (!response.IsSuccess)
			Assert.That(response.Error, Is.Not.Null, Describe(response));
	}

	/// <summary>The arguments for a call, or null when the operation takes something this test cannot make up.</summary>
	private static object?[]? Arguments(MethodInfo method)
	{
		var arguments = new List<object?>();
		foreach (var parameter in method.GetParameters())
		{
			var type = parameter.ParameterType;
			if (type == typeof(string))
				arguments.Add(MissingId);
			else if (type == typeof(CancellationToken))
				arguments.Add(default(CancellationToken));
			else if (parameter.HasDefaultValue)
				arguments.Add(parameter.DefaultValue);
			else if (type.IsClass && type.GetConstructor(Type.EmptyTypes) != null)
				arguments.Add(Activator.CreateInstance(type));
			else
				return null;
		}
		return arguments.ToArray();
	}
}
