
Player Player1 = new();
People Everybody = new();
Family Mother = new();
Games WhichGame = new();


Player1.bloodAmount = 100;

Player1.Stats();
while (Player1.bloodAmount != 0)
{
    if (Console.KeyAvailable)
    {
        string input = Console.ReadLine().ToLower();

        if (input == "pay")
        {
            Player1.PayDebt();
        }
        else if (input == "i")
        {
            Player1.Stats();
        }
        else if (input == "beg")
        {
            Player1.ChoosePerson();
            Player1.Beg(Mother);
        }
        else if (input == "sell")
        {
            Player1.SellBody();
            Player1.Stats();
        }
        else if (input == "gamble")
        {
            WhichGame.BlackJack(Player1);
        }
    }
    Thread.Sleep(100);
}

Player1.Dead();

Console.ReadLine();


