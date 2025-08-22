namespace scala_quaranta.Enumerations;

public enum CardType
{
    Ace = 1,
    Two = 2,
    Three = 3,
    Four = 4,
    Five = 5,
    Six = 6,
    Seven = 7,
    Eight = 8,
    Nine = 9,
    Ten = 10,
    Jack = 11,
    Queen = 12,
    King = 13,
    Joker = 14
}

public static class CardTypeExtensions
{
    public static string Symbol(this CardType cardType)
    {
        return cardType switch
        {
            CardType.Ace => "A",
            CardType.Two => "2",
            CardType.Three => "3",
            CardType.Four => "4",
            CardType.Five => "5",
            CardType.Six => "6",
            CardType.Seven => "7",
            CardType.Eight => "8",
            CardType.Nine => "9",
            CardType.Ten => "10",
            CardType.Jack => "J",
            CardType.Queen => "Q",
            CardType.King => "K",
            CardType.Joker => "Joker",
            _ => throw new Exception("Unknown card type: " + cardType)
        };
    }

    public static string Label(this CardType cardType)
    {
        return cardType switch
        {
            CardType.Ace => "Ace",
            CardType.Two => "2",
            CardType.Three => "3",
            CardType.Four => "4",
            CardType.Five => "5",
            CardType.Six => "6",
            CardType.Seven => "7",
            CardType.Eight => "8",
            CardType.Nine => "9",
            CardType.Ten => "10",
            CardType.Jack => "Jack",
            CardType.Queen => "Queen",
            CardType.King => "King",
            CardType.Joker => "Joker",
            _ => throw new Exception("Unknown card type: " + cardType)
        };
    }
}