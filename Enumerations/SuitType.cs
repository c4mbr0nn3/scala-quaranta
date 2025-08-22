namespace scala_quaranta.Enumerations;

public enum SuitType
{
    Heart = 0,
    Diamond = 1,
    Club = 2,
    Spade = 3,
    Joker = 4
}

public static class SuitTypeExtensions
{
    public static string Symbol(this SuitType suitType)
    {
        return suitType switch
        {
            SuitType.Heart => "󰋑",
            SuitType.Diamond => "󰣏",
            SuitType.Club => "󰣎",
            SuitType.Spade => "󰣑",
            SuitType.Joker => "󰓎",
            _ => throw new Exception("Unknown suit: " + suitType)
        };
    }

    public static string Label(this SuitType suitType)
    {
        return suitType switch
        {
            SuitType.Heart => "Heart",
            SuitType.Diamond => "Diamond",
            SuitType.Club => "Club",
            SuitType.Spade => "Spade",
            SuitType.Joker => "Joker",
            _ => throw new Exception("Unknown suit: " + suitType)
        };
    }
}