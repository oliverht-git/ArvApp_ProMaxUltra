using UnityEngine;

//Kod av Olle
public class Byte : Arv
{
    public GameObject startskärm;
    public GameObject spelskärm;
    public GameObject MC;

    public override void Start()
    {
        MC.transform.rotation = Quaternion.Euler(0, -125, 0);//Jag fick Euler raden från AI eftersom jag först skrev Vector3 men det fungerade inte
        startskärm.SetActive(true);
        spelskärm.SetActive(false);
        indexchange();
    }
    public override void indexchange()
    {
        base.indexchange();
    }

    public void nasta()//Uppdaterar index och anropar den ärvda metoden indexchange för att byta till rätt fordon
    {
        if (index < fordon.Length - 1)
        {
            index += 1;
        }
        else
        {
            index = 0;
        }

        indexchange();
    }

    public void foregaende()//Uppdaterar index och anropar den ärvda metoden indexchange för att byta till rätt fordon
    {
        if (index > 0)
        {
            index -= 1;
        }
        else
        {
            index = fordon.Length - 1;
        }

        indexchange();
    }

    public void start()
    {
        startskärm.SetActive(false);
        spelskärm.SetActive(true);
        MC.transform.rotation = Quaternion.Euler(0, 0, 0);
    }
}
