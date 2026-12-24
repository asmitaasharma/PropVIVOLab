class character
{
    public virtual void attack()
    {
        Console.WriteLine("Character attack");
    }
}
class warrior : character, iflyable
{
    public override void attack()
    {
        Console.WriteLine("warrior attack");
    }
    public void fly()
    {
        Console.WriteLine("warrior can fly");
    }
}
class maze : character
{
    public override void attack()
    {
        Console.WriteLine("maze attack");
    }
}

interface iflyable { void fly(); }

character hero1 = new warrior;
character hero2 = new maze;

hero1.attack();
hero1.fly();
hero2.attack();

