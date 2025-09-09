using System.Globalization;

Console.WriteLine("Du kommer fram till odenplan, buss eller promenad du till skolan?");
String transport = Console.ReadLine().ToLower();
if (transport == "promenad")
{
    Console.WriteLine("Du börjar promenera mot skolan");

    Console.WriteLine("Du kommer till ett övergånställe, stannar du? ja eller nej");
    string stannar = Console.ReadLine();
    if (stannar == "ja")
    {
        Console.WriteLine("Du stannar för övergångstället och början sedan gå till skolan, Grattis du har klarat spelet:)");
    }
    else if (stannar == "nej")
    {
        Console.WriteLine("Du blir påkörd, du har förlorat! Börja om:)");
    }
}
else if (transport == "buss")
{
    Console.WriteLine("du kliver på bussen");
    Console.WriteLine("blippar du ditt sl kort? Ja eller nej?");
    String sl = Console.ReadLine();
    if (sl == "ja")
    {
        Console.WriteLine("bussen kommer fram till skolan , grattis du har klarat spelet :)");
    }
    else if (sl == "nej")
    {
        Console.WriteLine("busschauffören säger till dig att gå ut! Du har förlorat! Börja om!");
    }
}

Console.ReadLine();
if (transport == "promenad") ;

{

}

Console.ReadLine();