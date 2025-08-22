using scala_quaranta.Enumerations;
using scala_quaranta.Models;

namespace scala_quaranta;

public static class DeckGenerator
{
    private const int TotalCards = 108;
    private const int SingleDeckCards = 52;
    private const int JokerCards = 4;

    public static Deck GenerateDeck()
    {
        var cards = new List<Card>();
        cards.AddRange(GenerateCards());
        cards.AddRange(GenerateCards());

        var checkTotal = cards.Count == TotalCards;
        var checkJoker = cards.Count(x => x is { Suit: SuitType.Joker, Type: CardType.Joker }) == JokerCards;

        if (!checkTotal) throw new Exception("Check total failed");
        if (!checkJoker) throw new Exception("Check joker failed");

        var deck = new Deck { Cards = cards };
        return deck.Shuffle();
    }

    private static List<Card> GenerateCards()
    {
        var suits = Enum.GetValues(typeof(SuitType)).Cast<SuitType>()
            .Where(x => x != SuitType.Joker)
            .ToList();
        var types = Enum.GetValues(typeof(CardType)).Cast<CardType>()
            .Where(x => x != CardType.Joker)
            .ToList();

        var cards = (from suit in suits
                from type in types
                select new Card { Suit = suit, Type = type })
            .ToList();

        cards.Add(new Card { Suit = SuitType.Joker, Type = CardType.Joker });
        cards.Add(new Card { Suit = SuitType.Joker, Type = CardType.Joker });

        return cards;
    }
}