using UnityEngine;

public class RangerSpecialHelper : MonoBehaviour
{
    public PariShot pari;
    public ImplosiveArrow implosive;
    public VitalShot vital; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pari = GetComponent<PariShot>();
        implosive = GetComponent<ImplosiveArrow>();
        vital = GetComponent<VitalShot>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CanShoot(string specialName)
    {
        switch (specialName)
        {
            case "Pari":
                pari.CanFire();
                break;
            case "Implosive":
                implosive.CanFire();
                break;
            case "Vital":
                vital.CanFire();
                break;
            default:
                break;
        }
    }
}
