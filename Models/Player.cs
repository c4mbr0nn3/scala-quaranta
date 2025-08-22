using System.Text;

namespace scala_quaranta.Models;

public class Player
{
    public int Id { get; set; }
    public Deck Deck { get; set; } = new Deck { Cards = [] };
    
    public int CardCount => Deck.Count;
    public bool HasCards => CardCount > 0;
    public bool HasOpened => CardCount < PlayersHolder.CardsPerPlayer;

    public Player AddCard(Card card)
    {
        Deck.Push(card);
        return this;
    }

    public Player DiscardCard(Card card)
    {
        Deck.Discard(card);
        return this;
    }

    public override string ToString()
    {
        var builder = new StringBuilder();
        builder.AppendLine($"ID: {Id}");
        builder.AppendLine($"Deck: {Deck}");
        return builder.ToString();
    }
}