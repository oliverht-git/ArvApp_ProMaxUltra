using System;

// Abstrakt basklass som representerar en hälsning beroende på tid på dagen.
public abstract class Tid
{
    // Hälsningen som ska visas för den aktuella tiden.
    public abstract string Hälsning { get; }

    // Skapar rätt typ av hälsning baserat på klockslaget.
    public static Tid Skapa(DateTime tid)
    {
        // Mellan klockan 05:00 och 11:59 är det morgon.
        if (tid.Hour >= 5 && tid.Hour < 12)
        {
            return new GutenMorgen();
        }

        // Mellan klockan 12:00 och 17:59 är det dag.
        if (tid.Hour >= 12 && tid.Hour < 18)
        {
            return new GutenTag();
        }

        // Övriga tider räknas som natt.
        return new GutenNacht();
    }
}

// Representerar en morgonhälsning.
public class GutenMorgen : Tid
{
    public override string Hälsning => "Guten Morgen";
}

// Representerar en daghälsning.
public class GutenTag : Tid
{
    public override string Hälsning => "Guten Tag";
}

// Representerar en natthälsning.
public class GutenNacht : Tid
{
    public override string Hälsning => "Guten Nacht";
}

// Programmets startpunkt.
public class Program
{
    public static void Main()
    {
        // Hämtar aktuell tid och skapar motsvarande hälsning.
        Tid aktuellTid = Tid.Skapa(DateTime.Now);

        // Skriver ut hälsningen i konsolen.
        Console.WriteLine(aktuellTid.Hälsning);
    }
}