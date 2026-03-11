
using System;
using System.Collections.Generic;

// Tämä esimerkki demonstroi geneerisiä luokkia C#:ssa.

// 1. Luodaan merkkijonoja (string) vastaanottava olio DataStorage-luokasta.
// Koska annamme tyypiksi <string>, varasto hyväksyy vain tekstiä.
DataStorage<string> strings = new DataStorage<string>();
strings.AddData("Matti Kuusisto");
strings.AddData("Jokukuja 5");
strings.AddData("Uusikaupunki");
strings.PrintData();

// 2. Luodaan kokonaislukuja (int) vastaanottava olio samasta luokasta.
DataStorage<int> numbers = new DataStorage<int>();
numbers.AddData(123456789);
numbers.AddData(987654321);
numbers.AddData(213123213);

// numbers.AddData("555555555"); 
//Yllä oleva rivi aiheuttaisi kääntäjävirheen, koska yritämme lisätä merkkijonon kokonaislukujen varastoon.

numbers.PrintData();

// 3. Luodaan desimaalilukuja (double) vastaanottava olio.
DataStorage<double> doubles = new DataStorage<double>();
doubles.AddData(3.15);
doubles.AddData(1.265);
doubles.AddData(2.345);
doubles.PrintData();



// Luodaan geneerinen luokka lisäämällä <T> (Type) parametri luokan nimen perään.
// Tämä luokka voi nyt dynaamisesti käsitellä mitä tahansa sille annettua tietotyyppiä.
class DataStorage<T>
{   
    //Luokasta löytyy fieldinä lista, mihin data tallennetaan.Lista käyttää samaa tyyppiä <T> kuin itse luokkakin.
    readonly List<T> data = new List<T>();

    // Metodi jolla lisätään elementtejä listaan. Ottaa vastaan elementin, jonka tyyppi on T
    public void AddData(T element)
    {
        data.Add(element);
        Console.WriteLine($"Data added: {element}");
    }

    // Metodi joka tulostaa listan sisällön
    public void PrintData()
    {
        Console.WriteLine();
        // typeof(T).Name hakee automaattisesti tyypin oikean nimen (esim. String, Int32)
        Console.WriteLine($"Printing contents of {typeof(T).Name} data storage:");
        Console.WriteLine("-----------------------------");
        
        foreach (T element in data) // Käydään läpi lista ja tulostetaan jokainen elementti, joka on tyyppiä T
        {
            Console.WriteLine(element);
        }
        
        Console.WriteLine("-----------------------------\n");
    }
}