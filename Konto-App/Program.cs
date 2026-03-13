int kontostand = 0;
int auswahl = -1;

while (auswahl != 0)
{
    Console.WriteLine("1 - Geld einzahhlen");
    Console.WriteLine("2 - Geld abheben");
    Console.WriteLine("3 - Kontostand anzeigen");
    Console.WriteLine("0 - Programm beenden");

    auswahl = int.Parse(Console.ReadLine()!);

    if (auswahl == 1)
    {
        Console.WriteLine("Wieviel möchtest du einzahlen?");
        int betrag = int.Parse(Console.ReadLine()!);

        kontostand = kontostand + betrag;
    }
    else if (auswahl == 2)
    {
        Console.WriteLine("Wieviel möchtest du abheben?");
        int betrag = int.Parse(Console.ReadLine()!);

        if (betrag <= kontostand)
        {
            kontostand = kontostand - betrag;
        }
        else
        {
            Console.WriteLine("Nicht genug Geld auf dem Konto");
        }

    }
    else if (auswahl == 3)
    {
        Console.WriteLine("Du hast noch " + kontostand + " Euro auf deinem Konto");
    }
    else if (auswahl == 0)
    {
        Console.WriteLine("Das Programm wird beendet");
    }
    else
    {
        Console.WriteLine("Ungültige Eingabe");




    }

}
Console.ReadLine();
























































































