List<string> partierLista = ["1. Pirat Partiet", "2. NTI Partiet", "3. Joakim von Anka Partiet", "4. Barkarbyiska Makterna", "5. Nykvarn Demokraterna"];
List<int> rösterLista = [0, 0, 0, 0, 0];
bool körValLoop = true;

while (körValLoop == true)
{
    foreach (var parti in partierLista)
    {
        Console.WriteLine(parti);
    }
    string val = Console.ReadLine();
    int valInt;
    if (val == "")
    {
        Console.Clear();
        for (int i = 0; i < partierLista.Count; i++)
        {
            Console.WriteLine($"{partierLista[i]}: {rösterLista[i]}");
        }
        körValLoop = false;
        Console.ReadLine();

    }
    else if (int.TryParse(val, out valInt) == false || partierLista.Count + 1 <= valInt)
    {
        Console.Clear();
        Console.WriteLine("try again");
    }
    else
    {
        rösterLista[valInt - 1] = rösterLista[valInt - 1] + 1;
        Console.Clear();
    }
}