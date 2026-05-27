using CashFlow.Application.ViewModels;
using CashFlow.Domain.Commands;
using CashFlow.Domain.Entities;

namespace CashFlow.Application.Mappings
{
    public interface ITransactionMapper
    {
        TransactionViewModel ToViewModel(Transaction transaction);
        IEnumerable<TransactionViewModel> ToViewModels(IEnumerable<Transaction> transactions);
        RegisterNewTransactionCommand ToRegisterNewTransactionCommand(TransactionViewModel transactionViewModel);
    }
}
