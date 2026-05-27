using CashFlow.Application.Interfaces;
using CashFlow.Application.Mappings;
using CashFlow.Application.ViewModels;
using CashFlow.Domain.Interfaces;
using FluentValidation.Results;
using NetDevPack.SimpleMediator;

namespace CashFlow.Application.Services
{
    public class TransactionAppService : ITransactionAppService
    {
        private readonly ITransactionMapper _mapper;
        private readonly IMediator _mediator;
        private readonly ITransactionRepository _transactionRepository;

        public TransactionAppService(ITransactionMapper mapper, IMediator mediator, ITransactionRepository transactionRepository)
        {
            _mapper = mapper;
            _mediator = mediator;
            _transactionRepository = transactionRepository;
        }

        public async Task<IEnumerable<TransactionViewModel>> GetAllToday()
        {
            return _mapper.ToViewModels(await _transactionRepository.GetAllToday());
        }

        public async Task<ValidationResult> Add(TransactionViewModel transactionViewModel)
        {
            var registerCommand = _mapper.ToRegisterNewTransactionCommand(transactionViewModel);
            return await _mediator.Send(registerCommand);
        }
    }
}
