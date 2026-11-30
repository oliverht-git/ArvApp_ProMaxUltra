using System;

public abstract class Tid
{
    public abstract string Hälsning { get; }

    public static Tid Skapa(DateTime tid)
    {
        if (tid.Hour >= 5 && tid.Hour < 12)
        {
            return new GutenMorgen();
        }

        if (tid.Hour >= 12 && tid.Hour < 18)
        {
            return new GutenTag();
        }

        return new GutenNacht();
    }
}

public class GutenMorgen : Tid
{
    public override string Hälsning => "Guten Morgen";
}

public class GutenTag : Tid
{
    public override string Hälsning => "Guten Tag";
}

public class GutenNacht : Tid
{
    public override string Hälsning => "Guten Nacht";
}

public class Program
{
    public static void Main()
    {
        Tid aktuellTid = Tid.Skapa(DateTime.Now);

        Console.WriteLine(aktuellTid.Hälsning);
    }
}