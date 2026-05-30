using Microsoft.EntityFrameworkCore;
using TechMove.Core.Dtos;
using TechMove.Web.Data;
using TechMove.Web.Models;
using TechMove.Web.Services;

namespace TechMove.Core.Application;

public interface IServiceRequestApplicationService
{
    Task<IReadOnlyList<ServiceRequestDto>> GetServiceRequestsAsync(CancellationToken cancellationToken = default);

    Task<ServiceRequestDto> CreateServiceRequestAsync(CreateServiceRequestRequest request, CancellationToken cancellationToken = default);

    Task<decimal> GetUsdToZarRateAsync(CancellationToken cancellationToken = default);
}

public class ServiceRequestApplicationService(
    TechMoveDbContext context,
    ICurrencyExchangeService exchangeService,
    ICurrencyCalculator currencyCalculator,
    IContractWorkflowService workflowService) : IServiceRequestApplicationService
{
    public async Task<IReadOnlyList<ServiceRequestDto>> GetServiceRequestsAsync(CancellationToken cancellationToken = default)
    {
        return await context.ServiceRequests
            .Include(request => request.Contract)
            .ThenInclude(contract => contract!.Client)
            .OrderByDescending(request => request.Id)
            .Select(ToDtoExpression())
            .ToListAsync(cancellationToken);
    }

    public async Task<ServiceRequestDto> CreateServiceRequestAsync(CreateServiceRequestRequest request, CancellationToken cancellationToken = default)
    {
        var contract = await context.Contracts
            .Include(item => item.Client)
            .FirstOrDefaultAsync(item => item.Id == request.ContractId, cancellationToken)
            ?? throw new InvalidOperationException("Select a valid contract.");

        workflowService.EnsureServiceRequestCanBeCreated(contract);

        var exchangeRate = await exchangeService.GetUsdToZarRateAsync(cancellationToken);
        var localCost = currencyCalculator.ConvertUsdToZar(request.UsdCost, exchangeRate);
        var serviceRequest = new ServiceRequest
        {
            ContractId = request.ContractId,
            Description = request.Description,
            UsdCost = request.UsdCost,
            ExchangeRate = exchangeRate,
            Cost = localCost,
            Status = request.Status,
            Contract = contract
        };

        context.ServiceRequests.Add(serviceRequest);
        await context.SaveChangesAsync(cancellationToken);

        return ToDto(serviceRequest);
    }

    public Task<decimal> GetUsdToZarRateAsync(CancellationToken cancellationToken = default)
    {
        return exchangeService.GetUsdToZarRateAsync(cancellationToken);
    }

    private static System.Linq.Expressions.Expression<Func<ServiceRequest, ServiceRequestDto>> ToDtoExpression()
    {
        return request => new ServiceRequestDto(
            request.Id,
            request.ContractId,
            request.Contract != null ? request.Contract.ServiceLevel : null,
            request.Contract != null && request.Contract.Client != null ? request.Contract.Client.Name : null,
            request.Description,
            request.UsdCost,
            request.ExchangeRate,
            request.Cost,
            request.Status);
    }

    private static ServiceRequestDto ToDto(ServiceRequest request)
    {
        return new ServiceRequestDto(
            request.Id,
            request.ContractId,
            request.Contract?.ServiceLevel,
            request.Contract?.Client?.Name,
            request.Description,
            request.UsdCost,
            request.ExchangeRate,
            request.Cost,
            request.Status);
    }
}