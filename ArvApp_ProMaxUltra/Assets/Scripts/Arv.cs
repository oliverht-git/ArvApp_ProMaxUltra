using UnityEngine;

//Kod av Olle
public class Arv : MonoBehaviour//Min arv-klass som mitt andra script ärver från
{
    //En array och en variabel
    public GameObject[] fordon;
    public int index;
    public virtual void Start()//När programmet startar sätter den variabeln index till 0
    {
        index = 0;
    }

    public virtual void indexchange()//Metod med en loop som växlar fordon så jag inte behöver upprepa loopen i subklassen
    {
        for (int i = 0; i < fordon.Length; i++)
        {
            fordon[i].SetActive(false);
        }
        fordon[index].SetActive(true);
    }
}
