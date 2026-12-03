using System;
using System.Collections.Generic;
using UnityEngine;

// Det som mäts under en runda. Uppdragen räknar ut hur långt man har kommit utifrån det här.
public class Runda
{
    public float distans;          // meter
    public float maxFartKmh;
    public int bilarForbi;         // bilar i samma riktning som man har kört om
    public int korfaltsbyten;
    public float langstUtanByte;   // längsta sträckan (meter) utan att byta körfält
}

// Ett uppdrag, t.ex. "Kör 2 km på en runda". Varje sorts uppdrag är en egen klass som ärver härifrån
// och bestämmer själv sin text, hur svårt det är och vad som mäts.
// Uppdrag som "summeras" räknas ihop över flera rundor, de andra måste klaras på en och samma runda.
public abstract class Uppdrag
{
    public int typ;          // vilken plats i Uppdragslista.Typer det skapades från (för att kunna sparas)
    public int mal;          // målet, t.ex. 2000 (meter)
    public int framsteg;     // sparat framsteg från tidigare rundor (bara för uppdrag som summeras)
    public int belonning;    // mynt
    public bool klart;       // klart (och belöningen utdelad) men inte ersatt än

    protected Uppdrag(int mal, int belonning) { this.mal = mal; this.belonning = belonning; }

    public abstract string Text { get; }
    /// <summary>Värdet som mäts under den här rundan.</summary>
    protected abstract int Matt(Runda r);
    public virtual bool Summeras => false;

    public int Nuvarande(Runda r) => klart ? mal : Mathf.Min(mal, (Summeras ? framsteg : 0) + (r != null ? Matt(r) : 0));
    public bool ArKlart(Runda r) => Nuvarande(r) >= mal;

    /// <summary>Sparar framsteget när rundan är slut.</summary>
    public void AvslutaRunda(Runda r) { if (Summeras && !klart) framsteg = Mathf.Min(mal, framsteg + Matt(r)); }

    /// <summary>Hur långt man har kommit, som text, t.ex. "1.2/5 km".</summary>
    public virtual string Framsteg(Runda r) => Nuvarande(r) + "/" + mal;

    protected static string Km(int meter) => (meter / 1000f).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + " km";
}

public class KorStracka : Uppdrag
{
    public KorStracka(int niva) : base(1000 + 500 * niva, 60 + 20 * niva) { }
    public override string Text => "Ride " + Km(mal) + " in one run";
    public override string Framsteg(Runda r) => (Nuvarande(r) / 1000f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "/" + Km(mal);
    protected override int Matt(Runda r) => (int)r.distans;
}

public class KorTotalt : Uppdrag
{
    public KorTotalt(int niva) : base(5000 + 2500 * niva, 80 + 25 * niva) { }
    public override string Text => "Ride " + Km(mal) + " in total";
    public override string Framsteg(Runda r) => (Nuvarande(r) / 1000f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "/" + Km(mal);
    public override bool Summeras => true;
    protected override int Matt(Runda r) => (int)r.distans;
}

public class NaFart : Uppdrag
{
    public NaFart(int niva) : base(Mathf.Min(170 + 15 * niva, 250), 50 + 20 * niva) { }
    public override string Text => "Reach " + mal + " km/h";
    protected override int Matt(Runda r) => Mathf.FloorToInt(r.maxFartKmh);
}

public class KorForbiBilar : Uppdrag
{
    public KorForbiBilar(int niva) : base(15 + 5 * niva, 60 + 20 * niva) { }
    public override string Text => "Overtake " + mal + " cars in one run";
    protected override int Matt(Runda r) => r.bilarForbi;
}

public class BytKorfalt : Uppdrag
{
    public BytKorfalt(int niva) : base(20 + 10 * niva, 50 + 15 * niva) { }
    public override string Text => "Change lanes " + mal + " times in one run";
    protected override int Matt(Runda r) => r.korfaltsbyten;
}

public class UtanKorfaltsbyte : Uppdrag
{
    public UtanKorfaltsbyte(int niva) : base(400 + 150 * niva, 60 + 20 * niva) { }
    public override string Text => "Ride " + mal + " m without changing lanes";
    protected override int Matt(Runda r) => (int)r.langstUtanByte;
}

public class SpelaRundor : Uppdrag
{
    public SpelaRundor(int niva) : base(3 + niva, 40 + 10 * niva) { }
    public override string Text => "Play " + mal + " runs";
    public override bool Summeras => true;
    protected override int Matt(Runda r) => 1;
}

// De tre uppdrag man har just nu. Klarade uppdrag byts mot nya (lite svårare) när rundan är slut.
public static class Uppdragslista
{
    public const int Antal = 3;

    // Alla sorters uppdrag. Siffran in är svårighetsnivån (hur många uppdrag man har klarat).
    public static readonly Func<int, Uppdrag>[] Typer =
    {
        n => new KorStracka(n),
        n => new KorTotalt(n),
        n => new NaFart(n),
        n => new KorForbiBilar(n),
        n => new BytKorfalt(n),
        n => new UtanKorfaltsbyte(n),
        n => new SpelaRundor(n),
    };

    static List<Uppdrag> lista;

    public static int AntalKlarade
    {
        get => PlayerPrefs.GetInt("UppdragKlara", 0);
        private set => PlayerPrefs.SetInt("UppdragKlara", value);
    }

    public static IReadOnlyList<Uppdrag> Aktiva { get { Ladda(); return lista; } }

    static void Ladda()
    {
        if (lista != null) return;
        lista = new List<Uppdrag>();
        for (int i = 0; i < Antal; i++)
        {
            var delar = PlayerPrefs.GetString("Uppdrag" + i, "").Split(';');
            Uppdrag u = null;
            if (delar.Length >= 4 && int.TryParse(delar[0], out int typ) && typ >= 0 && typ < Typer.Length)
            {
                u = Typer[typ](0);
                u.typ = typ;
                int.TryParse(delar[1], out u.mal);
                int.TryParse(delar[2], out u.framsteg);
                int.TryParse(delar[3], out u.belonning);
                // klarat (och belönat) förra gången spelet kördes, men aldrig utbytt
                if (delar.Length >= 5 && delar[4] == "1") u = null;
            }
            lista.Add(u ?? NyttUppdrag());
        }
        Spara();
    }

    // Ett nytt uppdrag av en sort man inte redan har.
    static Uppdrag NyttUppdrag()
    {
        var mojliga = new List<int>();
        for (int t = 0; t < Typer.Length; t++)
            if (!lista.Exists(u => u != null && u.typ == t)) mojliga.Add(t);
        int typ = mojliga[UnityEngine.Random.Range(0, mojliga.Count)];
        var nytt = Typer[typ](AntalKlarade);
        nytt.typ = typ;
        return nytt;
    }

    /// <summary>Delar ut belöningen för uppdrag som blev klara nyss. Returnerar dem.</summary>
    public static List<Uppdrag> KollaKlara(Runda r)
    {
        var nyss = new List<Uppdrag>();
        foreach (var u in Aktiva)
        {
            if (u.klart || !u.ArKlart(r)) continue;
            u.klart = true;
            SpelData.Mynt += u.belonning;
            AntalKlarade++;
            nyss.Add(u);
        }
        if (nyss.Count > 0) Spara();
        return nyss;
    }

    /// <summary>När rundan är slut: spara framsteg och byt ut klarade uppdrag mot nya.</summary>
    public static void AvslutaRunda(Runda r)
    {
        KollaKlara(r);
        foreach (var u in lista) u.AvslutaRunda(r);
        for (int i = 0; i < lista.Count; i++)
        {
            if (!lista[i].klart) continue;
            lista[i] = NyttUppdrag();   // det gamla finns kvar i listan medan det nya väljs, så det blir en annan sort
        }
        Spara();
    }

    static void Spara()
    {
        for (int i = 0; i < lista.Count; i++)
        {
            var u = lista[i];
            PlayerPrefs.SetString("Uppdrag" + i, u.typ + ";" + u.mal + ";" + u.framsteg + ";" + u.belonning + ";" + (u.klart ? 1 : 0));
        }
        PlayerPrefs.Save();
    }

    /// <summary>Glöm uppdragen i minnet (efter att sparad data har raderats).</summary>
    public static void Glom() => lista = null;
}
