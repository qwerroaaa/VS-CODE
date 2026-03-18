using PersonalFinanceCli.Application.Repositories;

namespace PersonalFinanceCli.Application.CommandHandlers;

public sealed class SetDefaultCardHandler
{
    private readonly ICardRepository _cardRepository;

    public SetDefaultCardHandler(ICardRepository cardRepository)
    {
        _cardRepository = cardRepository;
    }

    public void Handle(int cardId)
    {
        var card = _cardRepository.GetById(cardId) ?? throw new InvalidOperationException("Card not found.");

        _cardRepository.SetDefault(cardId);
    }
}
