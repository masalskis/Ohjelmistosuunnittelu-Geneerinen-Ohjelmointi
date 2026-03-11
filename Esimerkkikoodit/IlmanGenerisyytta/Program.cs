
// Ilman generisyyttä joudumme luomaan erilliset metodit eri tyyppisille listoille, vaikka niiden toiminnallisuus on sama.

List<string> names = new List<string>() {"Matti", "Teppo", "Jussi", "Kalle", "Pekka"};
List<int> numbers = new List<int>() {1, 2, 3, 4, 5};
List<double> decimals = new List<double>() {1.1, 2.2, 3.3, 4.4, 5.5};

PrintListString(names);
PrintListInt(numbers);
PrintListDouble(decimals);

// Joudumme luomaan kolme erilaista metodia, jotka tekevät saman asian, mutta eri tyyppisille listoille.
static void PrintListString(List<string> list)
{
    foreach (string item in list)
    {
        Console.WriteLine(item);
    }
}

static void PrintListInt(List<int> list)
{
    foreach (int item in list)
    {
        Console.WriteLine(item);
    }
}

static void PrintListDouble(List<double> list)
{
    foreach (double item in list)
    {
        Console.WriteLine(item);
    }
}
