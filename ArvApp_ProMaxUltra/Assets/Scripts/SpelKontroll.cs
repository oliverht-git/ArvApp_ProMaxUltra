using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Håller koll på spelet:
// - Farten ökar ju längre man kör (enligt den valda motorcykelns Motorcykeltyp).
// - Man tjänar mynt för varje meter, mäter rundan för uppdragen och visar det på skärmen.
// - Om motorcykeln kör in i en bil förlorar man. Då stannar trafiken, motorcykeln välter och glider
//   på sidan, och när den har stannat visas "You crashed" med hur långt man kom och vad man tjänade.
// Starta om med R, Mellanslag, Enter eller A på Joy-Con.
public class SpelKontroll : MonoBehaviour
{
    public MCTilt motorcykel;
    public TrafikHanterare trafik;

    [Header("Krockyta (meter)")]
    [Tooltip("Motorcykelns längd och bredd som räknas vid krock.")]
    public Vector2 motorcykelStorlek = new Vector2(2.0f, 0.7f);
    [Tooltip("En bils längd och bredd som räknas vid krock.")]
    public Vector2 bilStorlek = new Vector2(4.5f, 1.95f);

    [Header("Mynt")]
    [Tooltip("Hur många meter man måste köra för ett mynt (innan motorcykelns myntFaktor).")]
    public float meterPerMynt = 20f;

    [Header("Text på skärmen under spelet")]
    [Tooltip("Objektet som håller all text under spelet. Slås på när spelet startar.")]
    public GameObject hudRot;
    public TMP_Text fartText;
    public TMP_Text distansText;
    public TMP_Text myntText;
    public TMP_Text uppdragText;
    [Tooltip("Text mitt på skärmen när ett uppdrag blir klart.")]
    public TMP_Text meddelandeText;

    public bool SpeletSlut { get; private set; }
    public float Distans => runda.distans;
    public int MyntDennaRunda => Mathf.FloorToInt(runda.distans / meterPerMynt * (typ != null ? typ.myntFaktor : 1f));

    readonly Runda runda = new Runda();
    readonly Dictionary<TrafikBil, float> forraAvstand = new();
    Motorcykeltyp typ;
    int forraKorfalt;
    float utanByte, meddelandeTid;
    float tidSedanKrasch;
    bool nyttRekord;
    int uppdragsMynt;                 // mynt från uppdrag som blev klara den här rundan
    readonly List<Uppdrag> klaradeNu = new();
    GUIStyle rubrik, text;

    // OnEnable körs varje gång spelskärmen slås på (när man trycker Start), alltså efter att motorcykeln är vald.
    void OnEnable()
    {
        if (motorcykel == null) motorcykel = FindFirstObjectByType<MCTilt>();
        if (trafik == null) trafik = FindFirstObjectByType<TrafikHanterare>();
        typ = Motorcykeltyp.Vald();
        if (motorcykel != null && typ != null)
        {
            motorcykel.hastighet = typ.FartVid(runda.distans);
            motorcykel.bytesTid = typ.bytesTid;
            forraKorfalt = motorcykel.Korfalt;
            // bilarna som redan finns får en fart som passar motorcykelns startfart
            if (trafik != null && trafik.Bilar != null && runda.distans <= 0f)
                foreach (var bil in trafik.Bilar)
                    bil.onskadFart = bil.fart = motorcykel.hastighet / Random.Range(trafik.minFartskvot, trafik.maxFartskvot);
        }
        if (meddelandeText) meddelandeText.text = "";
        if (hudRot) hudRot.SetActive(!SpeletSlut);
    }

    void OnDisable() { if (hudRot) hudRot.SetActive(false); }

    void Update()
    {
        if (motorcykel == null || Time.deltaTime <= 0f) return;
        float dt = Time.deltaTime;

        if (SpeletSlut)
        {
            // texten visas först när motorcykeln har vält och glidit klart
            if (!motorcykel.Stannat) return;
            tidSedanKrasch += dt;
            var tb = Keyboard.current;
            var jc = JoyConHanterare.Instans;
            bool joyConKlick = jc != null && jc.Ansluten && jc.KlickTryckt;
            if (tidSedanKrasch > 0.8f && (joyConKlick || (tb != null &&
                (tb.rKey.wasPressedThisFrame || tb.spaceKey.wasPressedThisFrame || tb.enterKey.wasPressedThisFrame))))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        // Fart: ökar ju längre man har kört
        if (typ != null) motorcykel.hastighet = typ.FartVid(runda.distans);
        float steg = motorcykel.hastighet * dt;
        runda.distans += steg;
        runda.maxFartKmh = Mathf.Max(runda.maxFartKmh, motorcykel.hastighet * 3.6f);

        // Körfältsbyten
        if (motorcykel.Korfalt != forraKorfalt)
        {
            forraKorfalt = motorcykel.Korfalt;
            runda.korfaltsbyten++;
            utanByte = 0f;
        }
        else utanByte += steg;
        runda.langstUtanByte = Mathf.Max(runda.langstUtanByte, utanByte);

        Vector3 mc = motorcykel.transform.position;
        if (trafik != null)
        {
            float maxDx = (motorcykelStorlek.x + bilStorlek.x) * 0.5f;
            float maxDz = (motorcykelStorlek.y + bilStorlek.y) * 0.5f;
            foreach (var bil in trafik.Bilar)
            {
                Vector3 b = bil.transform.position;
                if (Mathf.Abs(b.x - mc.x) < maxDx && Mathf.Abs(b.z - mc.z) < maxDz)
                {
                    Forlora();
                    return;
                }
                // omkörning: en bil i samma riktning går från framför till bakom motorcykeln
                if (bil.riktning > 0)
                {
                    float d = b.x - mc.x;
                    if (forraAvstand.TryGetValue(bil, out float forra) && forra > 0f && d <= 0f && d > -20f) runda.bilarForbi++;
                    forraAvstand[bil] = d;
                }
            }
        }

        // Uppdrag som blir klara under rundan ger mynt direkt
        foreach (var u in Uppdragslista.KollaKlara(runda))
        {
            klaradeNu.Add(u);
            uppdragsMynt += u.belonning;
            VisaMeddelande("Mission complete!\n<size=60%>" + u.Text + "   +" + u.belonning + " coins</size>");
        }

        UppdateraText();
    }

    void VisaMeddelande(string s)
    {
        if (!meddelandeText) return;
        meddelandeText.text = s;
        meddelandeTid = 2.5f;
    }

    void UppdateraText()
    {
        if (fartText) fartText.text = Mathf.RoundToInt(motorcykel.hastighet * 3.6f) + "<size=50%> km/h</size>";
        if (distansText)
        {
            float rekord = SpelData.Rekord;
            distansText.text = (runda.distans / 1000f).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " km" +
                (rekord > 0f ? "\n<size=60%>Best " + (Mathf.Max(rekord, runda.distans) / 1000f).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " km</size>" : "");
        }
        if (myntText) myntText.text = (SpelData.Mynt + MyntDennaRunda) + " coins";
        if (uppdragText)
        {
            var sb = new System.Text.StringBuilder("<b>MISSIONS</b>\n");
            foreach (var u in Uppdragslista.Aktiva)
                sb.Append(u.klart ? "<color=#7CFC7C>" + u.Text + "  DONE!</color>\n"
                                  : u.Text + "  <color=#FFD54A>" + u.Framsteg(runda) + "</color>\n");
            uppdragText.text = sb.ToString();
        }
        if (meddelandeText && meddelandeTid > 0f)
        {
            meddelandeTid -= Time.deltaTime;
            meddelandeText.alpha = Mathf.Clamp01(meddelandeTid / 0.4f);
            if (meddelandeTid <= 0f) meddelandeText.text = "";
        }
    }

    void Forlora()
    {
        if (SpeletSlut) return;
        SpeletSlut = true;
        tidSedanKrasch = 0f;
        motorcykel.Krascha();
        if (trafik) trafik.pausad = true;

        // spara mynt, rekord och uppdrag
        SpelData.Mynt += MyntDennaRunda;
        if (runda.distans > SpelData.Rekord) { nyttRekord = SpelData.Rekord > 0f; SpelData.Rekord = runda.distans; }
        foreach (var u in Uppdragslista.KollaKlara(runda)) { klaradeNu.Add(u); uppdragsMynt += u.belonning; }
        Uppdragslista.AvslutaRunda(runda);

        // texten under spelet göms, slutskärmen tar över
        foreach (var t in new[] { fartText, distansText, myntText, uppdragText, meddelandeText })
            if (t) t.gameObject.SetActive(false);
    }

    void OnGUI()
    {
        if (!SpeletSlut || !motorcykel.Stannat) return;
        if (rubrik == null)
        {
            rubrik = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            text = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, richText = true };
        }
        rubrik.fontSize = Mathf.RoundToInt(Screen.height * 0.12f);
        text.fontSize = Mathf.RoundToInt(Screen.height * 0.045f);

        float a = Mathf.Clamp01(tidSedanKrasch / 0.6f);
        GUI.color = new Color(0f, 0f, 0f, 0.6f * a);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);

        float h = Screen.height, w = Screen.width;
        GUI.color = new Color(1f, 0.25f, 0.2f, a);
        GUI.Label(new Rect(0, h * 0.1f, w, h * 0.18f), "YOU CRASHED", rubrik);
        GUI.color = new Color(1f, 1f, 1f, a);

        float y = h * 0.32f, rad = h * 0.065f;
        GUI.Label(new Rect(0, y, w, rad), "You rode " + (runda.distans / 1000f).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " km", text); y += rad;
        if (nyttRekord) { GUI.Label(new Rect(0, y, w, rad), "<color=#FFD54A><b>NEW RECORD!</b></color>", text); y += rad; }
        else { GUI.Label(new Rect(0, y, w, rad), "Best: " + (SpelData.Rekord / 1000f).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " km", text); y += rad; }
        GUI.Label(new Rect(0, y, w, rad), $"<color=#FFD54A>+{MyntDennaRunda + uppdragsMynt} coins</color>   (total {SpelData.Mynt})", text); y += rad;
        foreach (var u in klaradeNu)
        {
            GUI.Label(new Rect(0, y, w, rad), $"<color=#7CFC7C>Mission complete: {u.Text}  +{u.belonning}</color>", text); y += rad;
        }
        if (tidSedanKrasch > 0.8f)
            GUI.Label(new Rect(0, h * 0.82f, w, h * 0.08f), "Press R, Space or A on the Joy-Con to ride again", text);
        GUI.color = Color.white;
    }

    [ContextMenu("Nollställ sparad data (mynt, rekord, köp, uppdrag)")]
    void NollStallSparat()
    {
        SpelData.NollStall();
        Uppdragslista.Glom();
        Debug.Log("Sparad data raderad.");
    }
}
