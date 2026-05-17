using TechMove.Web.Models;
using TechMove.Web.Services;

namespace TechMove.Tests;

public class BusinessLogicTests
{
    [Fact]
    public void ConvertUsdToZar_UsesProvidedRateAndRoundsToTwoDecimals()
    {
        var calculator = new CurrencyCalculator();

        var result = calculator.ConvertUsdToZar(125.55m, 18.4321m);

        Assert.Equal(2314.15m, result);
    }

    [Fact]
    public void ValidateSignedAgreement_RejectsExecutableFiles()
    {
        var validator = new FileValidationService();

        var error = Assert.Throws<InvalidOperationException>(() =>
            validator.ValidateSignedAgreement("signed-agreement.exe", "application/x-msdownload"));

        Assert.Contains("PDF", error.Message);
    }

    [Fact]
    public void ValidateSignedAgreement_AllowsPdfFiles()
    {
        var validator = new FileValidationService();

        validator.ValidateSignedAgreement("signed-agreement.pdf", "application/pdf");
    }

    [Theory]
    [InlineData(ContractStatus.Expired)]
    [InlineData(ContractStatus.OnHold)]
    public void EnsureServiceRequestCanBeCreated_BlocksExpiredAndOnHoldContracts(ContractStatus status)
    {
        var workflow = new ContractWorkflowService();
        var contract = new Contract { Status = status, ServiceLevel = "Premium" };

        var error = Assert.Throws<InvalidOperationException>(() =>
            workflow.EnsureServiceRequestCanBeCreated(contract));

        Assert.Contains("cannot be created", error.Message);
    }

    [Fact]
    public void EnsureServiceRequestCanBeCreated_AllowsActiveContracts()
    {
        var workflow = new ContractWorkflowService();
        var contract = new Contract { Status = ContractStatus.Active, ServiceLevel = "Premium" };

        workflow.EnsureServiceRequestCanBeCreated(contract);
    }
}
