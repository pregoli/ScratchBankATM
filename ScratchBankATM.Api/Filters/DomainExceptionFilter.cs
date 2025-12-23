using ScratchBankATM.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace ScratchBankATM.Api.Filters;

public class DomainExceptionFilter : IExceptionFilter
{
    private readonly ILogger<DomainExceptionFilter> _logger;
    private readonly ProblemDetailsFactory _problemDetailsFactory;

    public DomainExceptionFilter(
        ILogger<DomainExceptionFilter> logger,
        ProblemDetailsFactory problemDetailsFactory)
    {
        _logger = logger;
        _problemDetailsFactory = problemDetailsFactory;
    }

    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not IHasErrorInfo info)
            return;

        var correlationId = context.HttpContext.TraceIdentifier;
        var detail = context.Exception.Message;

        var problemDetails = _problemDetailsFactory.CreateProblemDetails(
                context.HttpContext,
                statusCode: info.StatusCode,
                title: info.Title,
                detail: detail);

        problemDetails
            .WithDomainInfo(info, correlationId)
            .WithExceptionDetails((DomainException)context.Exception);

        context.Result = new ObjectResult(problemDetails)
        {
            StatusCode = info.StatusCode
        };
        context.ExceptionHandled = true;

        _logger.LogWarning(
            "Handled domain exception {Type}: {Message} [CorrelationId: {CorrelationId}]",
            context.Exception.GetType().Name,
            detail,
            correlationId
        );
    }
}