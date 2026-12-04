
class Player
{
    public int money = 100;
    protected int debt = 1000000;
    protected int blood = 100;
    private string stringChoice;
    public int intChoise;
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
    public List<People> Everybody = new List<People>();
    public People Mother = new People { name = "Mother", savings = 100000, favorability = 80 };
    public People Father = new People { name = "Father", savings = 100000, favorability = 80 };
    public People Brother = new People { name = "Brother", savings = 10000, favorability = 65 };
    public People Sister = new People { name = "Sister", savings = 10000, favorability = 65 };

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

        Everybody.Add(Father);
        Everybody.Add(Mother);
        Everybody.Add(Brother);
        Everybody.Add(Sister);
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
        intChoise = -1;
        Console.WriteLine("How much do you want to pay of?");

        TryParse();
        while (intChoise < 0 || intChoise > money)
        {
            stringChoice = Console.ReadLine().ToLower();
            I = int.TryParse(stringChoice, out intChoise);
            if (intChoise < 0 || intChoise > money)
            {
                Console.WriteLine("I didnt work!");
            }
        }
        money -= intChoise;
        debt -= intChoise;
        Console.WriteLine(debt);

    }
    public void SellBody()
    {
        intChoise = -1;
        if (Body.Count < 1)
        {
            Console.WriteLine("You dont have any limbs left too sell!");
        }
        else
        {
            Console.WriteLine("Which body part do you want to sell?");
            for (int i = 0; i < Body.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Body[i].name} (Value: ${Body[i].value}, Blood Cost: {Body[i].bloodLoss}%)");
            }
            while (intChoise < 1 || intChoise > Body.Count)
            {
                if (!int.TryParse(Console.ReadLine(), out intChoise) || intChoise > 0)
                {
                    Console.WriteLine("Sold!");
                }
            }
            BodyPart selectedPart = Body[intChoise - 1];
            Body.RemoveAt(intChoise - 1);
            money += selectedPart.value;
            bloodAmount -= selectedPart.bloodLoss;
        }

    }
    public void ChoosePerson()
    {
        int Test = -1;
        if (Test == -1)
        {
            Console.WriteLine("Who do you want to beg?");
            for (int i = 0; i < Everybody.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Everybody[i].name} (Money: ${Everybody[i].savings}) favorability: {Everybody[i].favorability}%");
            }
        }
    }
    public void Beg(People person)
    {
        intChoise = -1;

        TryParse();
        Console.WriteLine("How much do you want to ask for?");
        while (intChoise < 0 || intChoise > person.savings)
        {
            stringChoice = Console.ReadLine().ToLower();
            I = int.TryParse(stringChoice, out intChoise);
            if (this.intChoise < person.savings && this.intChoise >= 0)
            {
                money += intChoise;
                person.savings -= intChoise;
                Console.WriteLine($"She gave you ${intChoise}!");
            }
            else if (this.intChoise < 0)
            {
                Console.WriteLine("I didnt work!");
            }
            else if (person.savings < this.intChoise)
            {
                Console.WriteLine("They don't have that much money!");
            }
        }

    }
    public void TryParse()
    {
        stringChoice = Console.ReadLine();
        int.TryParse(stringChoice, out intChoise);
    }
}
