using scala_quaranta.Models;

namespace scala_quaranta;

public class PlayersHolder
{
    public const int CardsPerPlayer = 13;
    public Dictionary<int, Player> Players { get; } = new();
    public required Deck StockPile { get; set; }
    public Deck DiscardPile { get; set; } = new Deck { Cards = [] };
    public 
    private int CurrentPlayerId { get; set; }
    public Player CurrentPlayer => Players[CurrentPlayerId];

    public bool AllPlayerHasCards => Players.Values.All(x => x.HasCards);

    public PlayersHolder CreatePlayer()
    {
        var player = new Player();
        var id = Players.Count == 0 ? 1 : Players.Keys.ToArray().Max() + 1;
        player.Id = id;
        Players.Add(player.Id, player);
        return this;
    }

    public void DistributeCards()
    {
        for (var i = 0; i < CardsPerPlayer; i++)
        {
            foreach (var player in Players.Values)
            {
                player.AddCard(StockPile.Pop());
            }
        }

        DiscardPile.Push(StockPile.Pop());

        CurrentPlayerId = Players.First().Value.Id;
    }

    public void NextTurn()
    {
        Console.WriteLine("===");
        Console.WriteLine($"It's Player {CurrentPlayerId} turn");
        Console.WriteLine("Your current deck is:");
        Console.WriteLine(CurrentPlayer.Deck);
        Console.WriteLine("Last discard card is:");
        Console.WriteLine($"{DiscardPile.NextCard()}");
        Console.WriteLine("Choose an option:");
        Console.WriteLine("1) Pick a card from stock pile");
        if (CurrentPlayer.HasOpened) Console.WriteLine("2) Pick a card from discarded pile");

        var action = Console.ReadLine();
        if (string.IsNullOrEmpty(action)) throw new Exception("Please enter a valid option");
        var actionId = int.Parse(action);
        var pickedCard = actionId switch
        {
            1 => StockPile.Pop(),
            2 => DiscardPile.Pop(),
            _ => throw new Exception("Please enter a valid option")
        };

        CurrentPlayer.AddCard(pickedCard);
        Console.WriteLine($"New Card has been picked: {pickedCard}");
        Console.WriteLine("Your  current deck is:");
        Console.WriteLine($"{CurrentPlayer.Deck}");

        Console.WriteLine("Choose an option:");
        Console.WriteLine("1) Meld");
        Console.WriteLine("2) Discard");
        if (CurrentPlayer.HasOpened) Console.WriteLine("3) Attach a card");
        action = Console.ReadLine();
        if (string.IsNullOrEmpty(action)) throw new Exception("Please enter a valid option");
        actionId = int.Parse(action);
        switch (actionId)
        {
            case 1:
                PerformMeld();
                break;
            case 2:
                PerformDiscard();
                Console.WriteLine("Last Discard  card is:");
                Console.WriteLine($"{DiscardPile.NextCard()}");
                break;
            case 3:
                AttachCard();
                break;
            default:
                throw new Exception("Please enter a valid option");
        }

        // Console.WriteLine($"Stock Pile has now {StockPile.Count} cards.");
        // var discardCard = CurrentPlayer.Deck.Shuffle().Pop();
        // Console.WriteLine($"Discarded card: {discardCard}");
        // DiscardPile.Push(discardCard);
        // Console.WriteLine($"Discard Pile has now {DiscardPile.Count} cards");

        CurrentPlayerId = CurrentPlayerId % Players.Count + 1;
        Console.WriteLine();
        Console.WriteLine();
    }

    private void PerformMeld()
    {
        throw new NotImplementedException();
    }

    private void PerformDiscard()
    {
        var playerDeck = CurrentPlayer.Deck;
        Console.WriteLine("Select the card to discard (write the number):");
        Console.WriteLine($"{playerDeck}");
        var selection = Console.ReadLine();
        if (string.IsNullOrEmpty(selection)) throw new Exception("Please enter a valid option");
        var selectionId = int.Parse(selection);
        var card = playerDeck.DiscardByIndex(selectionId);
        Console.WriteLine($"Card to be discarded: {card}");
        DiscardPile.Push(card);
    }

    private void AttachCard()
    {
        throw new NotImplementedException();
    }
}