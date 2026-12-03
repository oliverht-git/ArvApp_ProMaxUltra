using UnityEngine;

// Allt som sparas mellan rundor (och när spelet stängs): mynt, rekord, köpta motorcyklar och statistik.
// Sparas med PlayerPrefs.
public static class SpelData
{
    public static int Mynt
    {
        get => PlayerPrefs.GetInt("Mynt", 0);
        set { PlayerPrefs.SetInt("Mynt", Mathf.Max(0, value)); PlayerPrefs.Save(); }
    }

    /// <summary>Längsta sträckan på en runda, i meter.</summary>
    public static float Rekord
    {
        get => PlayerPrefs.GetFloat("Rekord", 0f);
        set { PlayerPrefs.SetFloat("Rekord", value); PlayerPrefs.Save(); }
    }

    public static bool ArUpplast(string id) => PlayerPrefs.GetInt("Upplast_" + id, 0) == 1;

    /// <summary>Köper en motorcykel om man har råd. Sant om köpet gick igenom.</summary>
    public static bool Kop(Motorcykeltyp mc)
    {
        if (mc == null || mc.Upplast || Mynt < mc.pris) return false;
        Mynt -= mc.pris;
        PlayerPrefs.SetInt("Upplast_" + mc.Id, 1);
        PlayerPrefs.Save();
        return true;
    }

    /// <summary>Raderar allt sparat (mynt, rekord, köp och uppdrag).</summary>
    public static void NollStall()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }
}
