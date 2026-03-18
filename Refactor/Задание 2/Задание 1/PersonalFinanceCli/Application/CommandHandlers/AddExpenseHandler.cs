using PersonalFinanceCli.Application.Repositories;
using PersonalFinanceCli.Domain.Entities;
using PersonalFinanceCli.Domain.ValueObjects;
using PersonalFinanceCli.Infrastructure.Time;

namespace PersonalFinanceCli.Application.CommandHandlers;

public sealed class AddExpenseHandler(
    ITransactionRepository transactionRepository,
    ICardRepository cardRepository,
    IClock clock)
{
    private readonly ITransactionRepository _transactionRepository = transactionRepository;
    private readonly ICardRepository _cardRepository = cardRepository;
    private readonly IClock _clock = clock;

    public Transaction Handle(decimal amount, string category, int? cardId, DateOnly? date, string? note)
    {
        ValidateAmount(amount);

        ValidateCategory(category);

        int resolvedCardId = ResolveCardId(cardId);
        
        var transaction = new Transaction
        {
            CardId = resolvedCardId,
            Amount = amount,
            Category = category,
            Date = date ?? _clock.Today,
            Note = note,
            Type = TransactionType.Expense
        };

        return _transactionRepository.Add(transaction);
    }

    private int ResolveCardId(int? cardId)
    {
        if (cardId.HasValue)
        {
            var byId = _cardRepository.GetById(cardId.Value) ?? throw new InvalidOperationException("Card not found.");
            return byId.Id;
        }

        var defaultCard = _cardRepository.GetDefaultByDataStore();
        if (defaultCard != null)
            return defaultCard.Id;

        var firstCard = _cardRepository.GetFirst() ?? throw new InvalidOperationException("No cards available.");
        return firstCard.Id;
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
            throw new InvalidOperationException("Amount must be > 0.");
    }

    private static void ValidateCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
            throw new InvalidOperationException("Category cannot be empty.");
    }
}
