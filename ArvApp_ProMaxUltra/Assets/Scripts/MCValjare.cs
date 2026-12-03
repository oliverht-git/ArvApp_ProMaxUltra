using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Visar information på skärmen där man väljer motorcykel: namn, egenskaper, pris, mynt, rekord och uppdrag.
// Är motorcykeln inte köpt än visas en Köp-knapp i stället för Klar.
// Vilken motorcykel som är vald läses från Byte (index i fordon-listan).
public class MCValjare : MonoBehaviour
{
    public Byte valjare;
    public Button klarKnapp;
    public Button kopKnapp;
    public TMP_Text kopText;
    public TMP_Text infoText;
    public TMP_Text myntText;
    public TMP_Text uppdragText;
    [Tooltip("Objektet som håller texten ovan. Syns bara medan man väljer motorcykel.")]
    public GameObject infoRot;

    void OnEnable() { if (infoRot) infoRot.SetActive(true); }
    void OnDisable() { if (infoRot) infoRot.SetActive(false); }

    Motorcykeltyp Vald =>
        valjare != null && valjare.fordon != null && valjare.index >= 0 && valjare.index < valjare.fordon.Length && valjare.fordon[valjare.index]
            ? valjare.fordon[valjare.index].GetComponent<Motorcykeltyp>() : null;

    void Update()
    {
        var mc = Vald;
        bool upplast = mc == null || mc.Upplast;

        if (klarKnapp) klarKnapp.gameObject.SetActive(upplast);
        if (kopKnapp)
        {
            kopKnapp.gameObject.SetActive(!upplast);
            if (!upplast)
            {
                kopKnapp.interactable = SpelData.Mynt >= mc.pris;
                if (kopText) kopText.text = "Buy – " + mc.pris + " coins";
            }
        }

        if (infoText && mc != null)
        {
            infoText.text = "<size=130%><b>" + mc.namn + "</b></size>" + (upplast ? "" : "  <color=#FF6B5B>LOCKED</color>") + "\n" +
                "Top speed " + Mathf.RoundToInt(mc.toppFart * 3.6f) + " km/h\n" +
                "Handling " + Staplar(Mathf.InverseLerp(0.8f, 0.3f, mc.bytesTid)) + "\n" +
                "Coins  ×" + mc.myntFaktor.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
        }

        if (myntText)
        {
            float rekord = SpelData.Rekord;
            myntText.text = "<color=#FFD54A>" + SpelData.Mynt + " coins</color>" +
                (rekord > 0f ? "\n<size=70%>Best " + (rekord / 1000f).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " km</size>" : "");
        }

        if (uppdragText)
        {
            var sb = new System.Text.StringBuilder("<b>MISSIONS</b>\n");
            foreach (var u in Uppdragslista.Aktiva)
                sb.Append(u.Text + "  <color=#FFD54A>" + u.Framsteg(null) + "</color>  <size=80%>(+" + u.belonning + ")</size>\n");
            uppdragText.text = sb.ToString();
        }
    }

    static string Staplar(float andel)
    {
        int n = Mathf.Clamp(Mathf.RoundToInt(andel * 5f), 1, 5);
        return "<b><cspace=0.12em><color=#FFD54A>" + new string('|', n) + "</color><color=#666>" + new string('|', 5 - n) + "</color></cspace></b>";
    }

    /// <summary>Köper den valda motorcykeln (Köp-knappen).</summary>
    public void Kop()
    {
        if (SpelData.Kop(Vald)) Debug.Log("Bought " + Vald.namn);
    }
}
