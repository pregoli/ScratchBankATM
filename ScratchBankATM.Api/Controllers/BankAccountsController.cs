using ScratchBankATM.Api.Models;
using ScratchBankATM.Application.Commands;
using ScratchBankATM.Application.Queries;
using ScratchBankATM.Application.Dtos;
using Microsoft.AspNetCore.Mvc;
using Paramore.Brighter;
using ScratchBankATM.Application.Interfaces;

namespace ScratchBankATM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BankAccountsController : ControllerBase
{
    private readonly IAmACommandProcessor _commandProcessor;
    private readonly IBankAccountQueryService _bankAccountQueryService;

    public BankAccountsController(
        IAmACommandProcessor commandProcessor,
        IBankAccountQueryService bankAccountQueryService)
    {
        _commandProcessor = commandProcessor;
        _bankAccountQueryService = bankAccountQueryService;
    }

    /// <summary>
    /// Creates a new bank account
    /// </summary>
    /// <param name="request">Account creation details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created account ID</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAccount(
        [FromBody] CreateAccountRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateBankAccountCommand(
            request.AccountNumber,
            request.OwnerName,
            request.InitialBalance);

        await _commandProcessor.SendAsync(command, cancellationToken: cancellationToken);

        Response.Headers.Location = $"/api/BankAccounts/{command.Id}";
        return Content(command.Id.ToString(), "text/plain");
    }

    /// <summary>
    /// Deposits money into a bank account
    /// </summary>
    /// <param name="accountId">Account identifier</param>
    /// <param name="request">Deposit transaction details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success confirmation</returns>
    [HttpPost("{accountId:guid}/deposit")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Deposit(
        Guid accountId,
        [FromBody] TransactionRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DepositMoneyCommand(
            accountId,
            request.Amount,
            request.Currency ?? "GBP");

        await _commandProcessor.SendAsync(command, cancellationToken: cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Withdraws cash from a bank account
    /// </summary>
    /// <param name="accountId">Account identifier</param>
    /// <param name="request">Withdrawal transaction details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success confirmation</returns>
    [HttpPost("{accountId:guid}/withdraw")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Withdraw(
        Guid accountId,
        [FromBody] TransactionRequest request,
        CancellationToken cancellationToken)
    {
        var command = new WithdrawCashCommand(
            accountId,
            request.Amount,
            request.Currency ?? "GBP");

        await _commandProcessor.SendAsync(command, cancellationToken: cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Deactivates a bank account
    /// </summary>
    /// <param name="accountId">Account identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success confirmation</returns>
    [HttpPost("{accountId:guid}/deactivate")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeactivateAccount(
        Guid accountId,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateAccountCommand(accountId);
        await _commandProcessor.SendAsync(command, cancellationToken: cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Gets bank account balance and basic information using specified query strategy
    /// </summary>
    /// <param name="accountId">Account identifier</param>
    /// <param name="strategy">Query strategy (Projection, EventReplay, Snapshot, Temporal)</param>
    /// <returns>Bank account balance and details</returns>
    [HttpGet("{accountId:guid}/balance")]
    [ProducesResponseType(typeof(BankAccountDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBalance(
        Guid accountId,
        [FromQuery] QueryStrategy? strategy = null)
    {
        var queryStrategy = strategy ?? QueryStrategy.Projection;

        var account = await _bankAccountQueryService.GetAccountBalanceAsync(
            new GetBankAccountQuery(accountId),
            queryStrategy);

        if (account is null)
            return NotFound();

        // Add header to show which strategy was used
        Response.Headers["X-Query-Strategy"] = queryStrategy.ToString();
        return Ok(account);
    }

    /// <summary>
    /// Gets monthly cash flow data for a bank account
    /// </summary>
    /// <param name="accountId">Account identifier</param>
    /// <param name="year">Optional year filter</param>
    /// <returns>Monthly cash flow data</returns>
    [HttpGet("{accountId:guid}/monthly-cashflow")]
    [ProducesResponseType(typeof(IEnumerable<MonthlyCashFlowDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMonthlyCashFlow(
        Guid accountId,
        [FromQuery] int? year = null)
    {
        var cashFlow = await _bankAccountQueryService.GetMonthlyCashFlowAsync(
            new GetMonthlyCashFlowQuery(accountId, year));

        if (!cashFlow.Any())
            return NotFound();

        return Ok(cashFlow);
    }

    /// <summary>
    /// Gets transaction history for a bank account
    /// </summary>
    /// <param name="accountId">Account identifier</param>
    /// <returns>Transaction history</returns>
    [HttpGet("{accountId:guid}/transactions")]
    [ProducesResponseType(typeof(TransactionsListDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTransactions(Guid accountId)
    {
        var transactionsResult = await _bankAccountQueryService.GetTransactionsAsync(
            new GetBankAccountTransactionsQuery(accountId));

        if (transactionsResult.Transactions.Count == 0)
            return NotFound();

        return Ok(transactionsResult);
    }

    /// <summary>
    /// Gets audit logs for a bank account
    /// </summary>
    /// <param name="accountId">Account identifier</param>
    /// <returns>Audit trail</returns>
    [HttpGet("{accountId:guid}/audit-logs")]
    [ProducesResponseType(typeof(BankAccountAuditListDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAuditLogs(Guid accountId)
    {
        var auditResult = await _bankAccountQueryService.GetAuditAsync(
            new GetBankAccountAuditQuery(accountId));

        if (auditResult.AuditLogs.Count == 0)
            return NotFound();

        return Ok(auditResult);
    }
}