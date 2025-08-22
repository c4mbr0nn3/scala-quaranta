// See https://aka.ms/new-console-template for more information

using scala_quaranta;

Console.WriteLine("Hello, World!");

var deck = DeckGenerator.GenerateDeck();

var playerHolder = new PlayersHolder { StockPile = deck };
playerHolder.CreatePlayer();
playerHolder.CreatePlayer();
playerHolder.DistributeCards();

while (playerHolder.AllPlayerHasCards)
{
    playerHolder.NextTurn();
}