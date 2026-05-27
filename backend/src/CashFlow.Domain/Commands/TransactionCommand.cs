using CashFlow.Domain.Enums;
using FluentValidation.Results;
using NetDevPack.SimpleMediator;

namespace CashFlow.Domain.Commands
{
    public abstract class TransactionCommand : IRequest<ValidationResult>
    {
        public string Id { get; protected set; } = string.Empty;

        public TypeEnum Type { get; set; }

        public string Title { get; protected set; } = string.Empty;

        public string Category { get; protected set; } = string.Empty;

        public decimal Amount { get; protected set; }

        public DateTime CreatedAt { get; protected set; }
    }
}
