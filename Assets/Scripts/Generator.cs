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
    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(UpgradeGen);
        video = FindFirstObjectByType<Video>();
        elecScript = FindAnyObjectByType<Elec>();
    }

    public void UpgradeGen()
    {
        switch (gameObject.tag)
        {
            case "Bicycle":
                elecScript.SetMult(1f);
                upgradeName = "Vélo";
                description = "Premier équipement pour génèrer de l'énergie.";
                price = 0;
                generatorIndex = 1;
                elecScript.SetElecBase(5);
                elecScript.SetBattery(1);
                break;
            case "Generator":
                elecScript.SetMult(1f);
                upgradeName = "Groupe électrogène";
                description = "Plus puissant qu'un vélo.";
                price = 2900;
                generatorIndex = 2;
                elecScript.SetElecBase(20);
                elecScript.SetBattery(2);
                break;
            case "Solar":
                elecScript.SetMult(1f);
                elecScript.SetElecBase(100);
                elecScript.SetBattery(2);
                generatorIndex = 3;
                upgradeName = "Panneau solaire";
                description = "Utilise le soleil pour faire le l'énergie.";
                price = 14000;
                break;
            case "Windmill":
                elecScript.SetMult(1f);
                elecScript.SetElecBase(500);
                elecScript.SetBattery(2);
                generatorIndex = 4;
                upgradeName = "Éolienne";
                description = "La puissance du vent converti en énergie.";
                price = 140000;
                break;
            case "Hydroelectricity":
                elecScript.SetMult(1f);
                elecScript.SetElecBase(2000);
                elecScript.SetBattery(2);
                generatorIndex = 5;
                upgradeName = "Barrage";
                description = "L'eau et l'électricité ne font pas bon mélange (mais là, si).";
                price = 940000;
                break;
            case "Biofuel":
                elecScript.SetMult(1f);
                elecScript.SetElecBase(10000);
                elecScript.SetBattery(2);
                generatorIndex = 6;
                upgradeName = "Centre biofuel";
                description = "De l'énergie BIO.";
                price = 5300000;
                break;
            case "Nuclear":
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
