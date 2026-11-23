using UnityEngine;

// Ett får som strövar omkring på gräset: går till en slumpad punkt i närheten, stannar och betar en
// stund, och går vidare. Benen svänger fram och tillbaka runt höften när det går.
// Fåret skapas av FarHjord, som också bestämmer inom vilket område det får gå.
public class Far : MonoBehaviour
{
    [Tooltip("Gånghastighet i meter per sekund.")]
    public float fart = 0.7f;
    [Tooltip("Hur snabbt fåret vänder sig (grader per sekund).")]
    public float vridHastighet = 90f;
    [Tooltip("Hur långt bort nästa mål kan ligga (meter).")]
    public float stravRadie = 7f;
    [Tooltip("Hur många grader benen svänger åt varje håll.")]
    public float benSving = 28f;
    [Tooltip("Hur många steg per meter.")]
    public float stegPerMeter = 1.6f;

    // Området fåret får gå inom (världens z) och vilken x-zon det hör till. Sätts av FarHjord.
    [HideInInspector] public float minZ, maxZ;

    Vector3 mal;
    float vilTid, stegFas, benVinkel;
    Transform[] benPivot = new Transform[4];   // fram vänster, fram höger, bak höger, bak vänster
    static readonly string[] BenNamn = { "Cube.001", "Cube.002", "Cube.003", "Cube.004" };

    void Awake()
    {
        // Lägg varje ben under en tom "höft" uppe vid benets överkant, så benet kan svänga runt den.
        // Själva benet flyttas inte i världen, så fårets form är densamma.
        for (int i = 0; i < 4; i++)
        {
            var ben = transform.Find(BenNamn[i]);
            if (ben == null) continue;
            var r = ben.GetComponent<Renderer>();
            var hoft = new GameObject("Höft_" + BenNamn[i]).transform;
            hoft.SetParent(transform, false);
            Vector3 b = r.bounds.center; b.y = r.bounds.max.y;
            hoft.position = b;
            hoft.rotation = transform.rotation;
            ben.SetParent(hoft, true);
            benPivot[i] = hoft;
        }
        stegFas = Random.value * Mathf.PI * 2f;
    }

    void Start() { NyttMal(); vilTid = Random.Range(0f, 3f); }

    /// <summary>Flyttar fåret (och dess mål) lika mycket, t.ex. när vägen hoppar tillbaka en period.</summary>
    public void Flytta(Vector3 d) { transform.position += d; mal += d; }

    /// <summary>Ställer fåret på en ny plats med en ny riktning.</summary>
    public void Placera(Vector3 pos)
    {
        transform.SetPositionAndRotation(pos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
        PaMarken();
        NyttMal();
        vilTid = Random.Range(0f, 3f);
    }

    void NyttMal()
    {
        Vector2 slump = Random.insideUnitCircle * stravRadie;
        mal = transform.position + new Vector3(slump.x, 0f, slump.y);
        mal.z = Mathf.Clamp(mal.z, minZ, maxZ);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        bool gar = false;

        if (vilTid > 0f)
        {
            vilTid -= dt;   // står still och betar
        }
        else
        {
            Vector3 till = mal - transform.position; till.y = 0f;
            if (till.magnitude < 0.3f)
            {
                vilTid = Random.Range(1.5f, 6f);
                NyttMal();
            }
            else
            {
                var malRot = Quaternion.LookRotation(till);   // fåret tittar mot +Z
                transform.rotation = Quaternion.RotateTowards(transform.rotation, malRot, vridHastighet * dt);
                // gå bara framåt när det ungefär tittar åt rätt håll
                if (Quaternion.Angle(transform.rotation, malRot) < 45f)
                {
                    float steg = fart * dt;
                    transform.position += transform.forward * steg;
                    stegFas += steg * stegPerMeter * Mathf.PI * 2f;
                    gar = true;
                }
                PaMarken();
            }
        }

        // Benen: diagonala par i takt (fram vänster + bak höger, fram höger + bak vänster).
        float malVinkel = gar ? Mathf.Sin(stegFas) * benSving : 0f;
        benVinkel = Mathf.Lerp(benVinkel, malVinkel, 1f - Mathf.Exp(-12f * dt));
        for (int i = 0; i < 4; i++)
        {
            if (benPivot[i] == null) continue;
            float v = (i == 0 || i == 2) ? benVinkel : -benVinkel;
            benPivot[i].localRotation = Quaternion.Euler(v, 0f, 0f);
        }
    }

    void PaMarken()
    {
        var p = transform.position;
        if (Physics.Raycast(new Vector3(p.x, p.y + 20f, p.z), Vector3.down, out var hit, 60f))
        {
            p.y = hit.point.y;
            transform.position = p;
        }
    }
}
