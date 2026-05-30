using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TechMove.Core.Dtos;
using TechMove.Web.Data;
using TechMove.Web.Models;
using TechMove.Web.Services;
using TechMove.Web.Services.Observers;

namespace TechMove.Core.Application;

public record AgreementDownloadResult(string FilePath, string DownloadFileName);

public interface IContractApplicationService
{
    Task<IReadOnlyList<ContractDto>> GetContractsAsync(ContractFilterRequest filter, CancellationToken cancellationToken = default);

    Task<ContractDto?> GetContractAsync(int id, CancellationToken cancellationToken = default);

    Task<ContractDto> CreateContractAsync(CreateContractRequest request, IFormFile? signedAgreement, CancellationToken cancellationToken = default);

    Task<ContractDto?> UpdateStatusAsync(int id, UpdateContractStatusRequest request, CancellationToken cancellationToken = default);

    Task<AgreementDownloadResult?> GetAgreementAsync(int id, CancellationToken cancellationToken = default);
}

public class ContractApplicationService(
    TechMoveDbContext context,
    IAgreementStorageService agreementStorage,
    IContractEventPublisher contractEventPublisher) : IContractApplicationService
{
    public async Task<IReadOnlyList<ContractDto>> GetContractsAsync(ContractFilterRequest filter, CancellationToken cancellationToken = default)
    {
        var query = context.Contracts
            .Include(contract => contract.Client)
            .AsQueryable();

        if (filter.StartDate.HasValue)
        {
            query = query.Where(contract => contract.StartDate >= filter.StartDate.Value);
        }

        if (filter.EndDate.HasValue)
        {
            query = query.Where(contract => contract.EndDate <= filter.EndDate.Value);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(contract => contract.Status == filter.Status.Value);
        }

        return await query
            .OrderByDescending(contract => contract.StartDate)
            .Select(ToDtoExpression())
            .ToListAsync(cancellationToken);
    }

    public async Task<ContractDto?> GetContractAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Contracts
            .Include(contract => contract.Client)
            .Where(contract => contract.Id == id)
            .Select(ToDtoExpression())
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<ContractDto> CreateContractAsync(CreateContractRequest request, IFormFile? signedAgreement, CancellationToken cancellationToken = default)
    {
        var contract = new Contract
        {
            ClientId = request.ClientId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            Status = request.Status,
            ServiceLevel = request.ServiceLevel
        };

        if (signedAgreement is not null)
        {
            var savedFile = await agreementStorage.SaveAsync(signedAgreement, cancellationToken);
            contract.SignedAgreementFileName = signedAgreement.FileName;
            contract.SignedAgreementPath = savedFile.StoredPath;
        }

        context.Contracts.Add(contract);
        await context.SaveChangesAsync(cancellationToken);
        await context.Entry(contract).Reference(item => item.Client).LoadAsync(cancellationToken);
        await contractEventPublisher.PublishAsync(new ContractEvent("ContractCreated", contract, DateTime.UtcNow), cancellationToken);

        return ToDto(contract);
    }

    public async Task<ContractDto?> UpdateStatusAsync(int id, UpdateContractStatusRequest request, CancellationToken cancellationToken = default)
    {
        var contract = await context.Contracts
            .Include(item => item.Client)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (contract is null)
        {
            return null;
        }

        contract.Status = request.Status;
        await context.SaveChangesAsync(cancellationToken);
        await contractEventPublisher.PublishAsync(new ContractEvent("ContractStatusChanged", contract, DateTime.UtcNow), cancellationToken);

        return ToDto(contract);
    }

    public async Task<AgreementDownloadResult?> GetAgreementAsync(int id, CancellationToken cancellationToken = default)
    {
        var contract = await context.Contracts
            .Where(item => item.Id == id)
            .Select(item => new { item.SignedAgreementPath, item.SignedAgreementFileName })
            .FirstOrDefaultAsync(cancellationToken);

        if (contract?.SignedAgreementPath is null || !File.Exists(contract.SignedAgreementPath))
        {
            return null;
        }

        return new AgreementDownloadResult(
            contract.SignedAgreementPath,
            contract.SignedAgreementFileName ?? "signed-agreement.pdf");
    }

    private static System.Linq.Expressions.Expression<Func<Contract, ContractDto>> ToDtoExpression()
    {
        return contract => new ContractDto(
            contract.Id,
            contract.ClientId,
            contract.Client != null ? contract.Client.Name : null,
            contract.StartDate,
            contract.EndDate,
            contract.Status,
            contract.ServiceLevel,
            contract.SignedAgreementFileName,
            !string.IsNullOrWhiteSpace(contract.SignedAgreementPath));
    }

    private static ContractDto ToDto(Contract contract)
    {
        return new ContractDto(
            contract.Id,
            contract.ClientId,
            contract.Client?.Name,
            contract.StartDate,
            contract.EndDate,
            contract.Status,
            contract.ServiceLevel,
            contract.SignedAgreementFileName,
            !string.IsNullOrWhiteSpace(contract.SignedAgreementPath));
    }
}