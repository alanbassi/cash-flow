using CashFlow.Application.ViewModels;
using CashFlow.Domain.Commands;
using CashFlow.Domain.Entities;

namespace CashFlow.Application.Mappings
{
    public sealed class TransactionMapper : ITransactionMapper
    {
        public TransactionViewModel ToViewModel(Transaction transaction)
        {
            return new TransactionViewModel
            {
                Amount = transaction.Amount,
                Category = transaction.Category,
                CreatedAt = transaction.CreatedAt,
                Title = transaction.Title,
                Type = transaction.Type
            };
        }

        public IEnumerable<TransactionViewModel> ToViewModels(IEnumerable<Transaction> transactions)
        {
            return transactions.Select(ToViewModel);
        }

        public RegisterNewTransactionCommand ToRegisterNewTransactionCommand(TransactionViewModel transactionViewModel)
        {
            return new RegisterNewTransactionCommand(
                transactionViewModel.Title,
                transactionViewModel.Type,
                transactionViewModel.Category,
                transactionViewModel.Amount);
        }
    }
}
