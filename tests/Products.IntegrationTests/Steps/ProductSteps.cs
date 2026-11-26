using System.Net;
using System.Text;
using Products.IntegrationTests.Support;
using Refit;
using Reqnroll;
using Xunit;

namespace Products.IntegrationTests.Steps;

[Binding]
public sealed class ProductSteps(IProductsApi api, ScenarioState state)
{
    [Given("the following products exist:")]
    public async Task GivenTheFollowingProductsExist(DataTable table)
    {
        foreach (var row in table.Rows)
        {
            var response = await api.CreateAsync(row.ToProductRequest());
            Assert.True(response.StatusCode == HttpStatusCode.Created, $"Could not create test product: {response.Error?.Content}");
            Remember(response);
        }
    }

    [When("I create a product:")]
    public async Task WhenICreateAProduct(DataTable table) =>
        Remember(await api.CreateAsync(table.SingleRow().ToProductRequest()));

    [When("I create a product with the JSON body:")]
    public async Task WhenICreateAProductWithTheJsonBody(string json) =>
        Remember(await api.CreateRawAsync(new StringContent(json, Encoding.UTF8, "application/json")));

    [When("I update product {string} with:")]
    public async Task WhenIUpdateProductWith(string name, DataTable table) =>
        Remember(await api.UpdateAsync(state.ProductId(name), table.SingleRow().ToProductRequest()));

    [When("I update the product with id {int} with:")]
    public async Task WhenIUpdateTheProductWithIdWith(int id, DataTable table) =>
        Remember(await api.UpdateAsync(id, table.SingleRow().ToProductRequest()));

    [When("I request the list of products")]
    public async Task WhenIRequestTheListOfProducts() =>
        state.LastResponse = await api.GetAllAsync();

    [When("I request product {string}")]
    public async Task WhenIRequestProduct(string name) =>
        state.LastResponse = await api.GetByIdAsync(state.ProductId(name));

    [When("I request the product with id {int}")]
    public async Task WhenIRequestTheProductWithId(int id) =>
        state.LastResponse = await api.GetByIdAsync(id);

    [When("I delete product {string}")]
    public async Task WhenIDeleteProduct(string name) =>
        state.LastResponse = await api.DeleteAsync(state.ProductId(name));

    [When("I delete the product with id {int}")]
    public async Task WhenIDeleteTheProductWithId(int id) =>
        state.LastResponse = await api.DeleteAsync(id);

    [When("I request the history of product {string}")]
    public async Task WhenIRequestTheHistoryOfProduct(string name) =>
        state.LastResponse = await api.GetHistoryAsync(state.ProductId(name));

    [When("I request the history of the product with id {int}")]
    public async Task WhenIRequestTheHistoryOfTheProductWithId(int id) =>
        state.LastResponse = await api.GetHistoryAsync(id);

    [Then("the product list contains:")]
    public void ThenTheProductListContains(DataTable table)
    {
        var expected = table.Rows.Select(row => (Name: row.Text("Name"), Price: row.Decimal("Price"))).ToList();
        var actual = state.LastContent<List<ProductSummary>>().Select(p => (Name: (string?)p.Name, Price: (decimal?)p.Price)).ToList();

        Assert.Equal(expected, actual);
    }

    [Then("the product details are:")]
    public void ThenTheProductDetailsAre(DataTable table)
    {
        var expected = table.SingleRow().ToProductRequest();
        var actual = state.LastContent<ProductDetails>();

        Assert.Equal(expected, new ProductRequest(actual.Name, actual.Category, actual.Price, actual.Quantity));
    }

    [Then("the response contains the location of the created product")]
    public void ThenTheResponseContainsTheLocationOfTheCreatedProduct()
    {
        var created = state.LastContent<ProductDetails>();
        var location = state.LastResponse!.Headers.Location;

        Assert.NotNull(location);
        Assert.Equal($"/api/v1/products/{created.Id}", location.IsAbsoluteUri ? location.AbsolutePath : location.OriginalString);
    }

    [Then("product {string} no longer exists")]
    public async Task ThenProductNoLongerExists(string name)
    {
        var response = await api.GetByIdAsync(state.ProductId(name));
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Then("the history contains the following entries:")]
    public void ThenTheHistoryContainsTheFollowingEntries(DataTable table)
    {
        var expected = table.Rows
            .Select(row => (row.Text("ChangeType"), row.Text("PropertyName"), row.Text("OldValue"), row.Text("NewValue")))
            .ToList();
        var actual = state.LastContent<List<ProductHistoryEntry>>()
            .Select(e => ((string?)e.ChangeType, e.PropertyName, e.OldValue, e.NewValue))
            .ToList();

        Assert.Equal(expected, actual);
    }

    private void Remember<T>(IApiResponse<T> response)
    {
        state.LastResponse = response;
        if (response is { IsSuccessStatusCode: true, Content: ProductDetails product })
        {
            state.ProductIds[product.Name] = product.Id;
        }
    }
}
