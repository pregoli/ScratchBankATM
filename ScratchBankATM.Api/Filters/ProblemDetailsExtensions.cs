using Microsoft.AspNetCore.Mvc;
using ScratchBankATM.Domain.Exceptions;

namespace ScratchBankATM.Api.Filters;

internal static class ProblemDetailsExtensions
{
    internal static ProblemDetails WithDomainInfo(
        this ProblemDetails pd,
        IHasErrorInfo info,
        string correlationId)
    {
        pd.Extensions["errorCode"] = info.ErrorCode;
        pd.Extensions["correlationId"] = correlationId;
        pd.Extensions["timestamp"] = DateTimeOffset.UtcNow.ToString("O");

        if (info.IsRetryable)
        {
            pd.Extensions["retryable"] = true;
            if (!string.IsNullOrWhiteSpace(info.RetryAdvice))
            {
                pd.Extensions["retryAdvice"] = info.RetryAdvice;
            }
        }

        return pd;
    }

    internal static ProblemDetails WithExceptionDetails(
        this ProblemDetails pd,
        DomainException ex)
    {
        switch (ex)
        {
            case AccountNotFoundException nf:
                pd.Extensions["accountId"] = nf.AccountId;
                break;

            case AccountNotActiveException a:
                pd.Extensions["accountId"] = a.AccountId;
                pd.Extensions["reason"] = "Account has been deactivated";
                break;

            case CurrencyMismatchException c:
                pd.Extensions["expectedCurrency"] = c.FirstCurrency;
                pd.Extensions["providedCurrency"] = c.SecondCurrency;
                pd.Extensions["supportedCurrencies"] = new[] { "GBP", "USD", "EUR" };
                break;

            case DepositAmountMustBePositiveException d:
                pd.Extensions["attemptedAmount"] = d.AttemptedAmount;
                pd.Extensions["minimumAmount"] = 0.01m;
                break;

            case WithdrawalAmountMustBePositiveException w:
                pd.Extensions["attemptedAmount"] = w.AttemptedAmount;
                pd.Extensions["minimumAmount"] = 0.01m;
                break;

            case InsufficientFundsException i:
                pd.Extensions["accountId"] = i.AccountId;
                pd.Extensions["requestedAmount"] = i.RequestedAmount;
                pd.Extensions["availableBalance"] = i.AvailableBalance;
                pd.Extensions["shortfall"] = i.RequestedAmount - i.AvailableBalance;
                break;

            case InvalidAccountNumberException inv:
                pd.Extensions["providedAccountNumber"] = inv.ProvidedAccountNumber;
                break;

            case InvalidAccountNumberLengthException invLen:
                pd.Extensions["providedAccountNumber"] = invLen.ProvidedAccountNumber;
                pd.Extensions["expectedLength"] = invLen.ExpectedLength;
                pd.Extensions["actualLength"] = invLen.ActualLength;
                pd.Extensions["format"] = $"Account number must be exactly {invLen.ExpectedLength} digits";
                break;

            case InvalidCurrencyException cur:
                pd.Extensions["providedCurrency"] = cur.ProvidedCurrency;
                break;

            case ConcurrencyException cc:
                pd.Extensions["aggregateId"] = cc.AggregateId;
                if (cc.ExpectedVersion > 0)
                {
                    pd.Extensions["expectedVersion"] = cc.ExpectedVersion;
                    pd.Extensions["actualVersion"] = cc.ActualVersion;
                }
                break;

                // Other DomainExceptions with no extra data can be omitted
        }

        return pd;
    }
}
