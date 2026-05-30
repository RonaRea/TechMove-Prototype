using System.Net;
using System.Net.Http.Json;
using TechMove.Core.Dtos;
using TechMove.Web.Models;

namespace TechMove.Tests;

public class ApiIntegrationTests(ApiWebApplicationFactory factory) : IClassFixture<ApiWebApplicationFactory>
{
    [Fact]
    public async Task GetContracts_ReturnsOkAndJsonPayload()
    {
        using var client = await factory.CreateAuthenticatedClientAsync();

        var response = await client.GetAsync("/api/contracts");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var contracts = await response.Content.ReadFromJsonAsync<List<ContractDto>>();

        Assert.NotNull(contracts);
        Assert.NotEmpty(contracts!);
    }

    [Fact]
    public async Task CreateContract_ThenPatchStatus_PersistsThroughApi()
    {
        using var client = await factory.CreateAuthenticatedClientAsync();
        using var createRequest = new MultipartFormDataContent
        {
            { new StringContent("1"), nameof(CreateContractRequest.ClientId) },
            { new StringContent(new DateTime(2026, 6, 1).ToString("O")), nameof(CreateContractRequest.StartDate) },
            { new StringContent(new DateTime(2027, 6, 1).ToString("O")), nameof(CreateContractRequest.EndDate) },
            { new StringContent(ContractStatus.Draft.ToString()), nameof(CreateContractRequest.Status) },
            { new StringContent("Enterprise"), nameof(CreateContractRequest.ServiceLevel) }
        };

        var createResponse = await client.PostAsync("/api/contracts", createRequest);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdContract = await createResponse.Content.ReadFromJsonAsync<ContractDto>();

        Assert.NotNull(createdContract);
        Assert.Equal(ContractStatus.Draft, createdContract!.Status);

        var patchResponse = await client.PatchAsJsonAsync($"/api/contracts/{createdContract.Id}/status", new UpdateContractStatusRequest
        {
            Status = ContractStatus.Active
        });

        Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);

        var updatedContract = await patchResponse.Content.ReadFromJsonAsync<ContractDto>();

        Assert.NotNull(updatedContract);
        Assert.Equal(ContractStatus.Active, updatedContract!.Status);
    }
}