//Character hero1 = new Character();
//hero1.Name = "Arjun";

//Character hero2 = new Character();
//hero2.Name = "Maya";

//Console.WriteLine($"{hero1.Name}--Hp:{hero1.Health}");

//Console.WriteLine($"{hero2.Name}--Hp:{hero2.Health}");

//Character hero1 = new Character("Arjun");
//Console.WriteLine($"{hero1.Name} joined! HP:{hero1.Health}");


//using System.Reflection.PortableExecutable;

//Character hero = new Character("Arjun");
//hero.TakeDamage(20);
//Console.WriteLine(hero.Health);

//Warrior w = new("Thor");
//Mage m = new("Merline");
//w.HeavySlash();
//m.CastFireball();


List<Character> squad = new()
{
    new Warrior("Thor"),
    new Mage("Merlin"),
    new Dragon("")
};

foreach (Character hero in squad)
{
    hero.Attack();

    if (hero is IFlyable flyer)
    {
        flyer.Fly();
    }
}