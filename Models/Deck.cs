using System.Text;

namespace scala_quaranta.Models;

public class Deck
{
    public required List<Card> Cards { get; set; }
    public int Count => Cards.Count;

    // TODO: implement IsValidInitialDeck computed method

    public override string ToString()
    {
        var builder = new StringBuilder();
        builder.AppendLine($"Cards count: {Cards.Count}");
        foreach (var card in Cards)
        {
            var index = Cards.IndexOf(card);
            builder.Append($"{index}) {card} ");
        }

        return builder.ToString();
    }

    public Deck Shuffle()
    {
        var random = new Random();
        for (var i = Cards.Count - 1; i > 0; i--)
        {
            var j = random.Next(0, i + 1);
            (Cards[i], Cards[j]) = (Cards[j], Cards[i]);
        }

        return this;
    }

    public Card Pop()
    {
        var index = Cards.Count - 1;
        var card = Cards[index];
        Cards.RemoveAt(index);
        return card;
    }

    public Deck Push(Card card)
    {
        Cards.Add(card);
        return this;
    }

    public bool Discard(Card card)
    {
        return Cards.Remove(card);
    }

    public Card DiscardByIndex(int index)
    {
        var card = Cards[index];
        Cards.RemoveAt(index);
        return card;
    }

    public Card NextCard()
    {
        var index = Cards.Count - 1;
        var card = Cards[index];
        return card;
    }
}