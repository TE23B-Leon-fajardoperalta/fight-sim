Fight();

static void Fight()
{
    int p1Hp = 100;
    int p2Hp = 100;
    int p2Dmg = 0;
    int p2Mon = 0;
    int p1Mon = 0;

    string p1Name = "veigar";
    string p2Name = "ass";

    while (p1Hp > 0 && p2Hp > 0)
    {
        Console.WriteLine($"{p2Name}: {p2Hp}");
        Console.WriteLine($"{p1Name}: {p1Hp}");


        p2Hp -= Random.Shared.Next(1, 25);


        p2Dmg = Random.Shared.Next(9);

        if (p2Dmg == 0)
        {
            p1Hp = 0;
        }
    }


    if (p1Hp > 0)
    {
        Console.WriteLine($"{p1Name} vann!");
        p1Mon += 25;

    }

    else if (p1Hp <= 0 && p2Hp <= 0)
    {
        Console.WriteLine("oavgjort");
        p1Mon += 10;
        p2Mon += 10;
    }

    else
    {
        Console.WriteLine($"{p2Name} vann!");
        p2Mon += 25;
    }
    Console.ReadLine();

}