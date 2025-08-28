Fight();

static void Fight()
{
    int p1Hp = 100;
    int p2Hp = 100;

    string p1Name = "Alex";
    string p2Name = "calin";

    while (p1Hp > 0 || p2Hp > 0)
    {
        Console.WriteLine($"{p1Name}: {p2Hp}");
        Console.WriteLine($"{p1Name}: {p1Hp}");


        p2Hp -= Random.Shared.Next(1, 25);
        p1Hp -= Random.Shared.Next(1, 25);
    }


    if (p1Hp > 0)
    {
        Console.WriteLine($"{p1Name} vann!");
    }

    else if (p1Hp <= 0 && p2Hp <= 0)
    {
        Console.WriteLine("oavgjort");
    }

    else
    {
        Console.WriteLine($"{p2Name} vann!");
    }
        Console.ReadLine();

}