using PersonalFinanceCli.Application.Repositories;
using PersonalFinanceCli.Domain.Entities;
using PersonalFinanceCli.Infrastructure.Time;

namespace PersonalFinanceCli.Application.CommandHandlers;

public sealed class SetDailyLimitHandler(ILimitRepository limitRepository, ICardRepository cardRepository, IClock clock)
{
    private readonly ILimitRepository _limitRepository = limitRepository;
    private readonly ICardRepository _cardRepository = cardRepository;
    private readonly IClock _clock = clock;

    public void Handle(decimal amount)
    {
        ValidateAmount(amount);

        var cards = _cardRepository.GetAll();
        ValidateCards(cards);

        var currency = _cardRepository.GetDefault()?.Currency
            ?? _cardRepository.GetFirst()?.Currency
            ?? cards[0].Currency;

        _limitRepository.Upsert(_clock.Today, amount, currency);
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
            throw new InvalidOperationException("Amount must be > 0.");
    }

    private static void ValidateCards(IReadOnlyCollection<Card> cards)
    {
        if (cards.Count == 0)
        {
            throw new InvalidOperationException("Cannot set limit without cards.");
        }
    }
}
