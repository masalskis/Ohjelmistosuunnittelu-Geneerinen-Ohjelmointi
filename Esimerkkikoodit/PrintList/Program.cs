using System;
using System.Collections.Generic;
// Esimerkkikoodi, joka näyttää kuinka tulostaa listan sisältö konsoliin generisen metodin avulla.



// Luodaan kolme erilaista listaa: yksi merkkijonoista, yksi kokonaisluvuista ja yksi desimaaliluvuista.
List<string> names = new List<string>() {"Matti", "Teppo", "Jussi", "Kalle", "Pekka"};
List<int> numbers = new List<int>() {1, 2, 3, 4, 5};
List<double> decimals = new List<double>() {1.1, 2.2, 3.3, 4.4, 5.5};

// Tulostetaan kaikki listat konsoliin käyttämällä samaa generistä metodia.
PrintList(names);
PrintList(numbers);
PrintList(decimals);

// Generinen metodi, joka ottaa listan minkä tahansa tyyppisistä elementeistä ja tulostaa ne konsoliin.
static void PrintList<T>(List<T> list)
{
    foreach (T item in list)
    {
        Console.WriteLine(item);
    }
}