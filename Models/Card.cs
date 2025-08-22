using scala_quaranta.Enumerations;

namespace scala_quaranta.Models;

public class Card
{
    public CardType Type { get; set; }
    public SuitType Suit { get; set; }

    public override string ToString()
    {
        return $"{Type.Symbol()}{Suit.Symbol()}";
    }
}