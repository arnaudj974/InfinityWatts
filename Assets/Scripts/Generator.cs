using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Generator : MonoBehaviour
{
    //public string[] generator = new string[] { "Pédale" , "Groupe électrogène" , "Panneau solaire" , "Éolienne" , "Barrage" , "Centre biofuel" , "Centrale nucléaire" 
    public int generatorIndex;
    public string upgradeName;
    public string description;
    public int price;
    public Button button;
    public TextMeshProUGUI generatorInfo;
    public Elec elecScript;
    public Video video;
    private void Start()
    {
        //button = GetComponent<Button>();
        ButtonEventManager.OnButtonClick += UpgradeGen;
        video = FindFirstObjectByType<Video>();
        elecScript = FindAnyObjectByType<Elec>();
    }

    void OnDestroy()
    {
        ButtonEventManager.OnButtonClick -= UpgradeGen;
    }

    public void UpgradeGen(string buttonName)
    {
        Debug.Log("Generator UpgradeGen " + buttonName);
        switch (buttonName)
        {
            case "bicycle":
                elecScript.SetMult(1f);
                upgradeName = "Vélo";
                description = "Premier équipement pour génèrer de l'énergie.";
                price = 0;
                generatorIndex = 1;
                elecScript.SetElecBase(5);
                elecScript.SetBattery(1);
                break;
            case "generator":
                elecScript.SetMult(1f);
                upgradeName = "Groupe électrogène";
                description = "Plus puissant qu'un vélo.";
                price = 2900;
                generatorIndex = 2;
                elecScript.SetElecBase(20);
                elecScript.SetBattery(2);
                break;
            case "solar":
                elecScript.SetMult(1f);
                elecScript.SetElecBase(100);
                elecScript.SetBattery(2);
                generatorIndex = 3;
                upgradeName = "Panneau solaire";
                description = "Utilise le soleil pour faire le l'énergie.";
                price = 14000;
                break;
            case "windmill":
                elecScript.SetMult(1f);
                elecScript.SetElecBase(500);
                elecScript.SetBattery(2);
                generatorIndex = 4;
                upgradeName = "Éolienne";
                description = "La puissance du vent converti en énergie.";
                price = 140000;
                break;
            case "hydroelectricity":
                elecScript.SetMult(1f);
                elecScript.SetElecBase(2000);
                elecScript.SetBattery(2);
                generatorIndex = 5;
                upgradeName = "Barrage";
                description = "L'eau et l'électricité ne font pas bon mélange (mais là, si).";
                price = 940000;
                break;
            case "biofuel":
                elecScript.SetMult(1f);
                elecScript.SetElecBase(10000);
                elecScript.SetBattery(2);
                generatorIndex = 6;
                upgradeName = "Centre biofuel";
                description = "De l'énergie BIO.";
                price = 5300000;
                break;
            case "nuclear":
                elecScript.SetMult(1f);
                elecScript.SetElecBase(50000);
                elecScript.SetBattery(2);
                generatorIndex = 7;
                upgradeName = "Centrale nucléaire";
                description = "La puissance de la fission nuclèaire";
                price = 52000000;
                break;
        }
        video.SetIndex(generatorIndex);
    }
}
