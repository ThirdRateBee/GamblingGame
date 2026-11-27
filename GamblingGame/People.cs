
class People
{
    public int favorability { get; set; }
    public int savings = 100;

    public void GiveMoney(Player You)
    {
        You.money += savings;
        savings -= savings;
    }
}