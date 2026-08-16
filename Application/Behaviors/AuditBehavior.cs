using Application.Helper;
using Application.Interfaces;
using Domain.Common;
using Domain.Entities;
using MediatR;
using System.Text.Json;

public sealed class AuditBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICommand<TResponse>
{
    private readonly IAuditLogRepository _auditRepository;
    private readonly ICurrentUser _currentUser;

    public AuditBehavior(
        IAuditLogRepository auditRepository,
        ICurrentUser currentUser)
    {
        _auditRepository = auditRepository;
        _currentUser = currentUser;
    }

    public async Task<TResponse> Handle(
    TRequest request,
    RequestHandlerDelegate<TResponse> next,
    CancellationToken cancellationToken)
    {
        try
        {
            var response = await next();

            AuditOutcome outcome = AuditOutcome.Success;
            string? errorMessage = null;

            if (response is IResult result &&
                !result.IsSuccess)
            {
                outcome = AuditOutcome.BusinessFailure;
                errorMessage = result.Error?.Message;
            }

            _auditRepository.Add(
                CreateAudit(
                    request,
                    outcome,
                    errorMessage));

            return response;
        }
        catch (Exception ex)
        {
            _auditRepository.Add(
                CreateAudit(
                    request,
                    AuditOutcome.TechnicalFailure,
                    ex.Message));

            throw;
        }
    }

    private AuditLog CreateAudit(
        TRequest request,
        AuditOutcome outcome,
        string? error)
    {
        var auditable = request as IAuditableCommand;

        return new AuditLog
        {
            //Id = Guid.NewGuid(),
            UserId = _currentUser.UserId,
            Action = typeof(TRequest).Name,
            EntityName = auditable?.EntityName,
            EntityId = auditable?.EntityId,
            Payload = AuditSerializer.Serialize(request),
            //Payload = JsonSerializer.Serialize(request),
            OccurredOnUtc = DateTime.UtcNow,
            Outcome = outcome,
            ErrorMessage = error,
            IpAddress = _currentUser.IpAddress
        };
    }
}