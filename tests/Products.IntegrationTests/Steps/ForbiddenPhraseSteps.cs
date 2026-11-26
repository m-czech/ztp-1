using System.Net;
using Products.IntegrationTests.Support;
using Refit;
using Reqnroll;
using Xunit;

namespace Products.IntegrationTests.Steps;

[Binding]
public sealed class ForbiddenPhraseSteps(IForbiddenPhrasesApi api, ScenarioState state)
{
    [Given("the following forbidden phrases exist:")]
    public async Task GivenTheFollowingForbiddenPhrasesExist(DataTable table)
    {
        foreach (var row in table.Rows)
        {
            var response = await api.AddAsync(new ForbiddenPhraseRequest(row.Text("Phrase")));
            Assert.True(response.StatusCode == HttpStatusCode.Created, $"Could not add test phrase: {response.Error?.Content}");
            Remember(response);
        }
    }

    [When("I add the forbidden phrase {string}")]
    public async Task WhenIAddTheForbiddenPhrase(string phrase) =>
        Remember(await api.AddAsync(new ForbiddenPhraseRequest(phrase)));

    [When("I delete the forbidden phrase {string}")]
    public async Task WhenIDeleteTheForbiddenPhrase(string phrase) =>
        state.LastResponse = await api.DeleteAsync(state.PhraseId(phrase));

    [When("I delete the forbidden phrase with id {int}")]
    public async Task WhenIDeleteTheForbiddenPhraseWithId(int id) =>
        state.LastResponse = await api.DeleteAsync(id);

    [When("I request the list of forbidden phrases")]
    public async Task WhenIRequestTheListOfForbiddenPhrases() =>
        state.LastResponse = await api.GetAllAsync();

    [Then("the forbidden phrase list contains exactly:")]
    public void ThenTheForbiddenPhraseListContainsExactly(DataTable table)
    {
        var expected = table.Rows.Select(row => row.Text("Phrase")).ToList();
        var actual = state.LastContent<List<ForbiddenPhrase>>().Select(p => (string?)p.Phrase).ToList();

        Assert.Equal(expected, actual);
    }

    private void Remember(IApiResponse<ForbiddenPhrase> response)
    {
        state.LastResponse = response;
        if (response is { IsSuccessStatusCode: true, Content: { } phrase })
        {
            state.PhraseIds[phrase.Phrase] = phrase.Id;
        }
    }
}
