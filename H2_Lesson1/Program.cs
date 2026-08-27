// KodestandardTjekliste.cs
//
// ØVELSESFIL — Modul 3, Lektion 5.
// Denne fil "virker" (den kompilerer og giver korrekte resultater), men
// overtræder Microsofts C#-kodestandard på en lang række punkter.
//
// DIN OPGAVE: Find og noter, hvilke KATEGORIER af fejl du kan se i filen
// (ikke bare hvert enkelt sted — men hvilken type problem det er), og ret
// derefter filen, så den fuldt ud overholder kodestandarden fra materiale.md.
//
// Underviserens facitliste findes i KodestandardTjekliste-FACIT.md i denne
// mappe — kig IKKE i den, før du selv har lavet øvelsen færdig.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class productCalculator
{
    const int maxQuantity = 100;

    static void Main(string[] args)
    {
        Console.WriteLine("Indtast antal varer:");
        int.TryParse(Console.ReadLine(), out int quantity);

        Console.WriteLine("Indtast pris pr. vare:");
        double.TryParse(Console.ReadLine(), out double price);

        double totalPris = quantity * price;

        if (totalPris > 500)
        {
            double y = totalPris * 0.15;
            double z = totalPris - y;
            Console.WriteLine("Rabat: " + y);
            Console.WriteLine("Total: " + z);
        }
        else
        {
            Console.WriteLine("Total: " + totalPris);
        }

        string message = Calculate_Status(quantity);
        Console.WriteLine(message);
    }

    static string Calculate_Status(int Quantity)
    {
        if (Quantity > 50)
        {
            return "Stor ordre";
        }
        return "Almindelig ordre";
    }
}

class customer
{
    public string Name { get; set; }
    public string PhoneNumber { get; set; }
}
