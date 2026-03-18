using PersonalFinanceCli.Application.Repositories;
using PersonalFinanceCli.Domain.Entities;
using PersonalFinanceCli.Domain.ValueObjects;

namespace PersonalFinanceCli.Application.CommandHandlers;

public sealed class AddCardHandler(ICardRepository cardRepository)
{
    private readonly ICardRepository _cardRepository = cardRepository;

    public Card Handle(string name, string currencyRaw, decimal? initialBalance)
    {
        ValidateName(name);
        var currency = ParseCurrency(currencyRaw);

        var card = new Card
        {
            Name = name,
            Currency = currency,
            InitialBalance = initialBalance ?? 0m,
            IsDefault = _cardRepository.GetAll().Count == 0
        };

        return _cardRepository.Add(card);
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException("Card name cannot be empty.");
        }
    }

    private static Currency ParseCurrency(string currencyRaw)
    {
        if (!Enum.TryParse<Currency>(currencyRaw, true, out var currency))
        {
            throw new InvalidOperationException("Unknown currency. Allowed: RUB, EUR.");
        }
        return currency;
    }
}
