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

using System.Security.Cryptography.X509Certificates;

class ProductCalculator
{
    public const int RabatGrænse = 500;
    public const int RabatProcent = 15;
    static void Main(string[] args)
    {
        List<VareEntry> indkøbsKurv = new(); 

        while (true)
        {
            Console.Write("Indtast varenavn: ");
            string varenavn = Console.ReadLine() ?? "";

            Console.Write("Indtast antal: ");
            int.TryParse(Console.ReadLine(), out int antal);

            Console.Write("Indtast pris pr enhed: ");
            decimal.TryParse(Console.ReadLine(), out decimal prisPrEnhed);

            VareEntry vare = new()
            {
                Navn = varenavn,
                Antal = antal,
                PrisPrEnhed = prisPrEnhed
            };

            indkøbsKurv.Add(vare);

            if(!VilIndtasteEndnuEnVare())
            {
                break;
            }
        }

        decimal samletPris = 0;
        foreach(var i in indkøbsKurv)
        {
            Console.WriteLine($"{i.Navn}: {i.Antal} stk á {i.PrisPrEnhed:N2}kr. = {i.GetTotalPris():N2}");
            samletPris += i.GetTotalPris();
        }

        Console.WriteLine($"Samlet pris før rabat: {samletPris:N2} kr.");

        if(samletPris < RabatGrænse)
        {
            Console.WriteLine("Ingen rabat (under 500)");
        }
        Console.WriteLine($"Samlet pris: {PrisMedRabat:N2}");
    }

    public static decimal PrisMedRabat(decimal pris)
    {
        return pris > RabatGrænse ? pris * (1 - RabatProcent / 100) : pris;
    }

    public static bool VilIndtasteEndnuEnVare()
    {
        while(true)
        {
            Console.Write("Vil du registrere endnu en vare= (j/n): ");
            switch(Console.ReadLine())
            {
                case "j":
                    return true;
                case "n":
                    return false;

                default:
                    Console.WriteLine("Ugyldigt svar, prøv igen");
                    break;
            }
        }
    }

}

class Customer
{
    public string Name { get; set; }
    public string PhoneNumber { get; set; }
}


class VareEntry
{
    public string Navn{ get; set; }
    public int Antal{ get; set; }
    public decimal PrisPrEnhed { get; set; }

    public decimal GetTotalPris()
    {
        return Antal * PrisPrEnhed;
    }
}