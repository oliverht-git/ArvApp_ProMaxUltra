using UnityEngine;

// Egenskaperna för en motorcykel man kan välja: namn, pris och hur den kör.
// Läggs på varje motorcykelmodell i listan "fordon" (t.ex. Model och KawasakiH2R).
// Motorcyklar med pris 0 är upplåsta från början, de andra köps med mynt.
public class Motorcykeltyp : MonoBehaviour
{
    public string namn = "Motorcykel";
    [Tooltip("Pris i mynt. 0 = upplåst från början.")]
    public int pris = 0;

    [Header("Fart (meter per sekund, 1 m/s = 3,6 km/h)")]
    [Tooltip("Farten när rundan börjar.")]
    public float startFart = 32f;
    [Tooltip("Högsta farten motorcykeln kan nå.")]
    public float toppFart = 70f;
    [Tooltip("Hur mycket farten ökar för varje kilometer man har kört.")]
    public float fartOkningPerKm = 10f;

    [Header("Styrning och mynt")]
    [Tooltip("Ungefär hur många sekunder ett körfältsbyte tar (lägre = smidigare).")]
    public float bytesTid = 0.55f;
    [Tooltip("Mynt gånger det här. 1,5 = 50 % fler mynt per kilometer.")]
    public float myntFaktor = 1f;

    /// <summary>Namnet som köpet sparas under.</summary>
    public string Id => gameObject.name;
    public bool Upplast => pris <= 0 || SpelData.ArUpplast(Id);

    /// <summary>Farten efter så här många meter.</summary>
    public float FartVid(float meter) => Mathf.Min(toppFart, startFart + fartOkningPerKm * meter / 1000f);

    /// <summary>Den motorcykel som syns just nu (den aktiva i listan).</summary>
    public static Motorcykeltyp Vald()
    {
        foreach (var t in FindObjectsByType<Motorcykeltyp>(FindObjectsSortMode.None))
            if (t.gameObject.activeInHierarchy) return t;
        return null;
    }
}
