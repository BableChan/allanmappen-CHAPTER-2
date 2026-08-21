List<string> Partier = ["1. Pirat Partiet", "2. NTI Partiet", "3. Joakim von Anka Partiet", "4. Barkarbyiska Makterna", "5. Nykvarn Demokraterna"];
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

int barkarbyiskaMakterna = 0;
for (int i = 0; i < röster.Count; i++)
{
    string röst = röster[i];

    if (röst == "1")
    {
        barkarbyiskaMakterna++;
    }
    else if (röst == "2")
    {

    }
}

Console.WriteLine("");