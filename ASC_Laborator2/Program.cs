using System;
using System.Text;

namespace ConversiiVirgulaFixa;

class ConversiiVirgulaFixa
{

    static void Main()
    {
        Console.WriteLine("Conversii între numere cu virgulă fixă. Bazele suportate sunt intre 2 si 16.");

        Console.WriteLine("Pentru a iesi, tastati 'exit':");
        while (true)
        {
            Console.Write("\nIntroduceti numar: ");
            string numar = Console.ReadLine().Trim().ToUpper();

            if (numar.ToLower() == "exit")
            {
                Console.WriteLine("Programul s-a încheiat.");
                break;
            }

            //validare numar
            if (!EsteNumarValid(numar))
            {
                Console.WriteLine("EROARE: Format numar invalid! Foloseste punct sau virgula pentru partea fractionara.");
                continue;
            }
            int baza1 = CitesteBaza("Introduceti baza sursa (2-16): ");
            int baza2 = CitesteBaza("Introduceti baza tinta (2-16): ");

            if (!EsteNumarValidInBaza(numar, baza1))
            {
                Console.WriteLine($"EROARE: Numărul {numar} nu este valid în baza {baza1}!");
                continue;
            }
            try
            {
                string rezultat = ConversieVirgulaFixa(numar, baza1, baza2);
                Console.WriteLine($"Rezultat: {numar} (baza {baza1}) = {rezultat} (baza {baza2})");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EROARE: Date de intrare invalide!");
            }
        }
    }
    static bool EsteNumarValid(string numar)
    {
        int countSeparatori = 0;
        foreach (char c in numar)
        {
            if (c == '.' || c == ',')
                countSeparatori++;
        }
        if (countSeparatori > 1)
            return false;
        return true;
    }
    static int CitesteBaza(string mesaj)
    {
        int baza;
        while (true)
        {
            Console.Write(mesaj);
            if (int.TryParse(Console.ReadLine(), out baza))
            {
                if (baza >= 2 && baza <= 16)
                    return baza;
                else
                    Console.WriteLine($"EROARE:Baza trebuie să fie între 2 si 16. Ai introdus baza {baza}");

            }
            else

                Console.WriteLine("EROARE: Introdu un numar valid pentru baza.");
        }
    }

    static bool EsteNumarValidInBaza(string numar, int baza)
    {
        const string caractereValide = "0123456789ABCDEF";

        string numarprocesat = numar.Replace(',', '.');
        string[] parti = numarprocesat.Split('.');

        string parteIntreaga = parti[0];
        string parteFractionara = parti.Length > 1 ? parti[1] : "";

        foreach (char c in parteIntreaga)
        {
            int valoare = caractereValide.IndexOf(c);
            if (valoare == -1 || valoare >= baza)
                return false;
        }
        foreach (char c in parteFractionara)
        {
            int valoare = caractereValide.IndexOf(c);
            if (valoare == -1 || valoare >= baza)
                return false;
        }
        return true;
    }

    static string ConversieVirgulaFixa(string numar, int baza1, int baza2)
    {
        // Normalizare separator zecimal
        string numarProcesat = numar.Replace(',', '.');
        string[] parti = numarProcesat.Split('.');
        string parteIntreaga = parti[0];
        string parteFractionara = parti.Length > 1 ? parti[1] : "0";

        // Conversiile se realizeaza prin baza 10
        int intreg10 = ConvertesteInBaza10(parteIntreaga, baza1);
        double fractionar10 = ConvertesteFractionarInBaza10(parteFractionara, baza1);

        string intregBaza2 = ConvertesteDinBaza10(intreg10, baza2);
        string fractionarBaza2 = ConvertesteFractionarDinBaza10(fractionar10, baza2);

        if (fractionarBaza2 == "0")
            return intregBaza2;
        else
            return $"{intregBaza2}.{fractionarBaza2}";
    }

    static double ConvertesteFractionarInBaza10(string fractionar, int baza)
    {
        if (fractionar == "0") return 0;

        double rezultat = 0;
        string caractere = "0123456789ABCDEF";

        for (int i = 0; i < fractionar.Length; i++)
        {
            int valoare = caractere.IndexOf(fractionar[i]);
            if (valoare == -1)
                throw new ArgumentException($"Cifră invalidă '{fractionar[i]}' pentru baza {baza}");

            rezultat += valoare / Math.Pow(baza, i + 1);
        }
        return rezultat;
    }

    static string ConvertesteFractionarDinBaza10(double fractionar, int baza, int precizie = 15)

    {
        if (fractionar == 0) return "0";

        StringBuilder rezultat = new StringBuilder();
        string caractere = "0123456789ABCDEF";


        for (int i = 0; i < precizie && fractionar > 0; i++)
        {
            fractionar *= baza;
            int parteIntreaga = (int)fractionar;
            rezultat.Append(caractere[parteIntreaga]);
            fractionar -= parteIntreaga;

            if (Math.Abs(fractionar) < 1e-15) break;
        }

        return rezultat.Length > 0 ? rezultat.ToString() : "0";
    }

    static string ConvertesteDinBaza10(int numar, int baza)
    {
        if (numar == 0) return "0";

        StringBuilder rezultat = new StringBuilder();
        string caractere = "0123456789ABCDEF";

        while (numar > 0)
        {
            int rest = numar % baza;
            rezultat.Insert(0, caractere[rest]);
            numar /= baza;
        }
        return rezultat.ToString();
    }

    static int ConvertesteInBaza10(string numar, int baza)
    {
        int rezultat = 0;
        string caractere = "0123456789ABCDEF";

        for (int i = 0; i < numar.Length; i++)
        {
            int valoare = caractere.IndexOf(numar[numar.Length - 1 - i]);
            if (valoare == -1)
                throw new ArgumentException($"Cifră invalidă '{numar[numar.Length - 1 - i]}'");

            rezultat += valoare * (int)Math.Pow(baza, i);
        }
        return rezultat;
    }
}