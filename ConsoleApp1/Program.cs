List<string> Partier = ["Pirat Partiet", "NTI Partiet", "Joakim von Anka Partiet", "Barkarbyiska Makterna", "Nykvarn Demokraterna"];
List<string> röster = [];
while (true)
{
    foreach (var parti in Partier)
    {
        Console.WriteLine(parti);
    }

    string partiVal = Console.ReadLine();

    if (partiVal.ToLower() == "q")
    {
        break;
    }
    röster.Add(partiVal);

    Console.Clear();
}