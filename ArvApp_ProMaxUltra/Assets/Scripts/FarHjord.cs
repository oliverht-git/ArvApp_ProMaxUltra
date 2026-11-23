using System.Collections.Generic;
using UnityEngine;

// Skapar en massa får som strövar på gräset bredvid vägen, på båda sidor.
// Fåren finns bara i ett område runt motorcykeln: får som hamnat långt bakom flyttas långt fram
// igen, så det alltid finns får att köra förbi. När motorcykeln flyttas tillbaka en vägperiod
// (MCTilt.OnVarldFlyttad) flyttas fåren lika mycket, precis som trafiken.
public class FarHjord : MonoBehaviour
{
    [Tooltip("Fårmodellen (Assets/Djur/Far.fbx).")]
    public GameObject farModell;
    [Tooltip("Motorcykeln som fåren placeras runt. Tomt = letas upp automatiskt.")]
    public Transform motorcykel;
    [Tooltip("Antal får.")]
    public int antal = 70;
    [Tooltip("Fårets storlek. 0,25 ger ett får som är ungefär 1,1 m långt och 1 m högt.")]
    public float skala = 0.25f;

    [Header("Gräsytor (världens z, meter)")]
    [Tooltip("Höger sida om vägen: mellan vägrenen och skogen.")]
    public Vector2 hogerSida = new Vector2(-31f, -12f);
    [Tooltip("Vänster sida om vägen, bortom den mötande körbanan.")]
    public Vector2 vansterSida = new Vector2(29f, 47f);

    [Header("Område runt motorcykeln (meter i x)")]
    public float bakom = 60f;
    public float framfor = 500f;

    readonly List<Far> faren = new();

    void Start()
    {
        if (motorcykel == null)
        {
            var mc = FindFirstObjectByType<MCTilt>(FindObjectsInactive.Include);
            if (mc != null) motorcykel = mc.transform;
        }
        if (farModell == null || motorcykel == null) { enabled = false; return; }

        float mx = motorcykel.position.x;
        for (int i = 0; i < antal; i++)
        {
            var go = Instantiate(farModell, transform);
            go.name = "Får " + (i + 1);
            go.transform.localScale = Vector3.one * skala;
            var far = go.AddComponent<Far>();
            SattOmrade(far, i % 2 == 0);
            far.Placera(SlumpPunkt(far, mx - bakom, mx + framfor));
            faren.Add(far);
        }
        MCTilt.OnVarldFlyttad += VarldFlyttad;
    }

    void OnDestroy() => MCTilt.OnVarldFlyttad -= VarldFlyttad;

    void SattOmrade(Far far, bool hoger)
    {
        var sida = hoger ? hogerSida : vansterSida;
        far.minZ = sida.x;
        far.maxZ = sida.y;
    }

    static Vector3 SlumpPunkt(Far far, float minX, float maxX) =>
        new Vector3(Random.Range(minX, maxX), 0f, Random.Range(far.minZ, far.maxZ));

    void VarldFlyttad(float dx)
    {
        var d = new Vector3(dx, 0f, 0f);
        foreach (var f in faren) if (f) f.Flytta(d);
    }

    void Update()
    {
        if (motorcykel == null) return;
        float mx = motorcykel.position.x;
        foreach (var f in faren)
        {
            if (!f) continue;
            // får långt bakom motorcykeln dyker upp igen långt fram
            if (f.transform.position.x < mx - bakom)
                f.Placera(SlumpPunkt(f, mx + framfor * 0.8f, mx + framfor));
        }
    }
}
