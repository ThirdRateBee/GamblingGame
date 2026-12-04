
class Games
{
    private string stringChoice;
    public int intChoise;
    public void BlackJack(Player m)
    {
        while (intChoise < 1)
        {
            MoneyAmount();
            if (intChoise < m.money && intChoise > 0)
            {
                Console.WriteLine($"You bet ${intChoise}");
                m.money -= intChoise;
            }
            else
            {
                Console.WriteLine("It cant be 0 or less!");
            }
        }

        Console.WriteLine("Stand : 1");
        Console.WriteLine("Hit : 2");
        Console.WriteLine("Double : 3");
        Console.WriteLine("Split : 4");
        Console.WriteLine("Surrender : 5");

        stringChoice = Console.ReadLine();



    }

    public void MoneyAmount()
    {
        Console.WriteLine("How much money do you want to bet?");
        stringChoice = Console.ReadLine();
        int.TryParse(stringChoice, out intChoise);
    }
}