int p1Hp = 100;
int p2Hp = 100;
int p1Mon = 0;
int p2Mon = 0;
string player1Name = "veigar";
string player2Name = "ass";

(p1Hp, p2Hp) = Fight(p1Hp, p2Hp, p1Name: player1Name, p2Name: player2Name);


if (p1Hp > 0)
{
    Console.WriteLine($"------------------");
    Console.WriteLine($"{player2Name}: {p2Hp}");
    Console.WriteLine($"{player1Name} vann!");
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
    Console.WriteLine($"------------------");
    Console.WriteLine($"{player1Name}: {p1Hp}");
    Console.WriteLine($"{player2Name} vann!");
    p2Mon += 25;
    // if (p2Mon > 25)
    // {

    // }
}
Console.ReadLine();









static (int, int) Fight(int p1Hp = 100, int p2Hp = 100, int p2Crit = 1, string p1Name = "veigar", string p2Name = "ass")
{


    while (p1Hp > 0 && p2Hp > 0)
    {
        Console.WriteLine($"{p2Name}: {p2Hp}");
        Console.WriteLine($"{p1Name}: {p1Hp}");


        p2Hp -= Random.Shared.Next(1, 25);


        p2Crit = Random.Shared.Next(9);

        if (p2Crit == 0)
        {
            p1Hp = 0;

        }
        else if (p2Hp < 0)
        {
            p2Hp = 0;
        }
    }
    return (p1Hp, p2Hp);
}
