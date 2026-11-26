using System.Text.Json;
using Products.IntegrationTests.Support;
using Reqnroll;
using Xunit;

namespace Products.IntegrationTests.Steps;

[Binding]
public sealed class CommonSteps(ScenarioState state)
{
    [Then("the response status code is {int}")]
    public void ThenTheResponseStatusCodeIs(int expected)
    {
        var response = state.LastResponse ?? throw new InvalidOperationException("No request has been sent.");
        var actual = (int)response.StatusCode;

        Assert.True(expected == actual, $"Expected status {expected}, got {actual}. Body: {response.Error?.Content}");
    }

    [Then("the response contains a validation error for field {string}")]
    public void ThenTheResponseContainsAValidationErrorForField(string field) =>
        Assert.Contains(field, ValidationErrors().Keys);

    [Then("the validation error for field {string} contains {string}")]
    public void ThenTheValidationErrorForFieldContains(string field, string text)
    {
        var errors = ValidationErrors();
        Assert.Contains(field, errors.Keys);
        Assert.Contains(errors[field], message => message.Contains(text, StringComparison.OrdinalIgnoreCase));
    }

    [Then("the response contains no validation error for field {string}")]
    public void ThenTheResponseContainsNoValidationErrorForField(string field) =>
        Assert.DoesNotContain(field, ValidationErrors().Keys);

    private Dictionary<string, string[]> ValidationErrors()
    {
        var content = state.LastResponse?.Error?.Content
            ?? throw new InvalidOperationException("The last response is not an error response.");

        var problem = JsonSerializer.Deserialize<ProblemResponse>(content, JsonSerializerOptions.Web);
        return problem?.Errors ?? throw new InvalidOperationException($"The response has no validation errors: {content}");
    }
}
