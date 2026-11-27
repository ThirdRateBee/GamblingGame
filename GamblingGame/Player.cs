
class Player
{
    public int money = 100;
    protected int debt = 1000000;
    protected int blood = 100;
    private string Choice;
    bool I;
    public int bloodAmount
    {
        get
        {
            return blood;
        }
        set
        {
            blood = Math.Max(value, 0);
            if (blood > 100)
            {
                blood = 100;
            }
            else if (blood < 0)
            {
                blood = 0;
            }
        }
    }
    // public List<Family> FamilyMembers = new List<Family>();
    // public Family Mother = new();

    // This is where i create all the body parts you are able to sell
    public List<BodyPart> Body = new List<BodyPart>();
    public BodyPart RightHand = new BodyPart { name = "Right hand", value = 500, bloodLoss = 10 };
    public BodyPart LeftHand = new BodyPart { name = "Left hand", value = 500, bloodLoss = 10 };
    public BodyPart RightArm = new BodyPart { name = "Right Arm", value = 2000, bloodLoss = 30 };
    public BodyPart LeftArm = new BodyPart { name = "Left Arm", value = 2000, bloodLoss = 30 };
    public BodyPart RightLeg = new BodyPart { name = "Right Leg", value = 4000, bloodLoss = 50 };
    public BodyPart LeftLeg = new BodyPart { name = "Left Leg", value = 4000, bloodLoss = 50 };
    public BodyPart RightFoot = new BodyPart { name = "Right Foot", value = 10000, bloodLoss = 15 };
    public BodyPart leftFoot = new BodyPart { name = "Left Foot", value = 10000, bloodLoss = 15 };
    public Player()
    {
        // This is where I add the body parts to the player
        Body.Add(RightHand);
        Body.Add(LeftHand);

        Body.Add(RightArm);
        Body.Add(LeftArm);

        Body.Add(RightLeg);
        Body.Add(LeftLeg);

        Body.Add(RightFoot);
        Body.Add(leftFoot);
    }
    public void Stats()
    {
        Console.WriteLine($"Cash: {money}$");
        Console.WriteLine($"Debt: {debt}$");
        Console.WriteLine($"blood left: {bloodAmount}%");
    }
    public void Dead()
    {
        Console.WriteLine($"---");
        Console.WriteLine($"You are dead!");
        Console.WriteLine($"You died with ${money} and with a ${debt} debt left");
    }
    public void PayDebt()
    //Pays of the debt the player has based on the amount of money they choose to pay with.
    {
        int amount = -1;
        Console.WriteLine("How much do you want to pay of?");

        while (amount < 0 || amount > money)
        {
            Choice = Console.ReadLine().ToLower();
            I = int.TryParse(Choice, out amount);
            if (amount < 0 || amount > money)
            {
                Console.WriteLine("I didnt work!");
            }
        }
        money -= amount;
        debt -= amount;
        Console.WriteLine(debt);

    }
    public void SellBody()
    {
        int sellChoice = -1;
        if (Body.Count < 1)
        {
            Console.WriteLine("You dont have any limbs left too sell!");
        }
        else
        {
            Console.WriteLine("Which body part do you want to sell?");
            for (int i = 0; i < Body.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Body[i].name} (Value: {Body[i].value}$, Blood Cost: {Body[i].bloodLoss}%)");
            }
            while (sellChoice < 1 || sellChoice > Body.Count)
            {
                if (!int.TryParse(Console.ReadLine(), out sellChoice) || sellChoice > 0)
                {
                    Console.WriteLine("Sold!");
                }
            }
            BodyPart selectedPart = Body[sellChoice - 1];
            Body.RemoveAt(sellChoice - 1);
            money += selectedPart.value;
            bloodAmount -= selectedPart.bloodLoss;
        }

    }
    public void Beg(People person)
    {
        int begAmount = -1;
        Console.WriteLine("How much do you want to ask for?");
        while (begAmount < 0 || begAmount > person.savings)
        {
            Choice = Console.ReadLine().ToLower();
            I = int.TryParse(Choice, out begAmount);
            if (begAmount < person.savings && begAmount >= 0)
            {
                money += begAmount;
                person.savings -= begAmount;
                Console.WriteLine($"She gave you ${begAmount}!");
            }
            else if (begAmount < 0)
            {
                Console.WriteLine("I didnt work!");
            }
            else if (person.savings < begAmount)
            {
                Console.WriteLine("They don't have that much money!");
            }
        }
        
    }
}

