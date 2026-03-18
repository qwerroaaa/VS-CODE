using PersonalFinanceCli.Application.Repositories;
using PersonalFinanceCli.Domain.Entities;
using PersonalFinanceCli.Domain.ValueObjects;

namespace PersonalFinanceCli.Application.Services;

public sealed class CushionService(ICardRepository cardRepository)
{
    public const string TransferToCushionCategory = "Transfer to cushion";
    public const string TransferFromIncomeCategory = "Transfer from income";

    private const string CushionExactName = "Финансовая подушка";
    private const string CushionPartialName = "подушка";
    private const string SalaryKey = "Зарплата";

    private readonly ICardRepository _cardRepository = cardRepository;

    public Card? FindCushionByName()
    {
        var cards = _cardRepository.GetAll();
        return cards.FirstOrDefault(c => c.Name == CushionExactName);
    }

    public Card? FindCushionByContains()
    {
        var cards = _cardRepository.GetAll();
        return cards.FirstOrDefault(c => c.Name.Contains(CushionPartialName, StringComparison.OrdinalIgnoreCase));
    }

    public Card CreateCushion(Currency currency)
    {
        var existing = FindCushionByName();
        if (existing != null)
             return existing;
        

        return _cardRepository.Add(new Card
        {
            Name = CushionExactName,
            Currency = currency,
            InitialBalance = 0m,
            IsDefault = false,
            IsCushion = true
        });
    }

    public decimal DefaultTransferAmount(decimal incomeAmount, string category)
    {
        var hasSalaryWord = category.Contains(SalaryKey, StringComparison.OrdinalIgnoreCase);

        if (incomeAmount < 10m) return 1m;
        
        var percentage = hasSalaryWord ? 0.20m : 0.10m;
        return RoundValue(incomeAmount * percentage);
    }

    public static decimal RoundValue(decimal value)
    {
        return Math.Floor(value * 100m) / 100m;
    }
}
