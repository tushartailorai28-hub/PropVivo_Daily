//class Character
//{
//    public string Name;
//    public int Health = 100;

//}

//using System.Security.Principal;

class Character
{
    public string Name;
    public int Health = 100;
    public Character(string name)
    {
        Name = name;
    }
    public virtual void Attack()
    {
        Console.WriteLine($"{Name} attacks");
    }
    public virtual void Attack(int power)
    {
        Console.WriteLine($"{Name} deals {power} dmg!");
    }
}

//public int Health= 100;

//class Character
//{
//    public string Name;
//    public int Health { get; private set; } = 100;

//    public void TakeDamage(int damage)
//    {
//        if (damage <= 0) return;
//        Health -= damage;
//    }
//    public Character(string name)
//    {
//        Name = name;
//    }
//}

//hero.Health = 999;

//public class Character
//{
//    public string Name { get; set; }

//    public Character(string name)
//    {
//        Name = name;
//    }

//    public virtual void Attack()
//    {
//        Console.WriteLine($"{Name} attacks!");
//    }
//}



