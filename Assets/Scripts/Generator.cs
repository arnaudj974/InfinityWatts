using System.Data.SqlTypes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Generator : MonoBehaviour
{
    //public string[] generator = new string[] { "Pédale" , "Groupe électrogène" , "Panneau solaire" , "Éolienne" , "Barrage" , "Centre biofuel" , "Centrale nucléaire" 
    public static int genLvl;
    string s_lvl = "GeneratorLvl";
    public string upgradeName;
    public string description;
    public Elec elecScript;
    Money money;
    UpgradeManager upgradeManager;
    public Video video;
    private void Start()
    {
        video = FindFirstObjectByType<Video>();
        elecScript = FindFirstObjectByType<Elec>();
        money = FindFirstObjectByType<Money>();
        upgradeManager = FindFirstObjectByType<UpgradeManager>();
    }
    private void Awake()
    {
        genLvl = 1;
    }
    public void UpgradeGen(string buttonName)
    {
        int price = 0;
        int elec = 0;
        int generatorIndex = 0;
        switch (buttonName)
        {
            case "bicycle":
                elec = 5;
                upgradeName = "Vélo";
                description = "Premier équipement pour génèrer de l'énergie.";
                price = 0;
                generatorIndex = 1;
                break;
            case "generator":
                upgradeName = "Groupe électrogène";
                description = "Plus puissant qu'un vélo.";
                price = 2900;
                generatorIndex = 2;
                elec = 20;
                break;
            case "solar":
                elec = 100;
                generatorIndex = 3;
                upgradeName = "Panneau solaire";
                description = "Utilise le soleil pour faire le l'énergie.";
                price = 14000;
                break;
            case "windmill":
                elec = 500;
                generatorIndex = 4;
                upgradeName = "Éolienne";
                description = "La puissance du vent converti en énergie.";
                price = 140000;
                break;
            case "hydroelectricity":
                elec = 2000;
                generatorIndex = 5;
                upgradeName = "Barrage";
                description = "L'eau et l'électricité ne font pas bon mélange (mais là, si).";
                price = 940000;
                break;
            case "biofuel":
                elec = 10000;
                generatorIndex = 6;
                upgradeName = "Centre biofuel";
                description = "De l'énergie BIO.";
                price = 5300000;
                break;
            case "nuclear":
                elec = 50000;
                generatorIndex = 7;
                upgradeName = "Centrale nucléaire";
                description = "La puissance de la fission nuclèaire";
                price = 52000000;
                break;
        }
        Debug.Log(upgradeManager.GetIndex() / 8 + " >= " + (generatorIndex - 1));
        if (genLvl < generatorIndex && (upgradeManager.GetIndex()/8 >= generatorIndex - 1) && money.Buy(price))
        {
            Debug.Log("Generator UpgradeGen " + buttonName);
            elecScript.SetElecBase(elec);
            elecScript.SetBattery(2);
            elecScript.SetMult(1f);
            video.SetIndex(generatorIndex - 1);
            genLvl = generatorIndex;
            upgradeManager.SetIndex(generatorIndex - 1);
        }
    }

    void Save()
    {
        SaveManager.Instance.SetValue(s_lvl, genLvl);
    }

    void Load()
    {
        genLvl = SaveManager.Instance.GetValue(s_lvl);
    }

    void OnEnable()
    {
        SaveManager.OnLoad += Load;
        SaveManager.OnSave += Save;
        ButtonEventManager.OnButtonClick += UpgradeGen;
    }

    void OnDisable()
    {
        ButtonEventManager.OnButtonClick -= UpgradeGen;
        SaveManager.OnLoad -= Load;
        SaveManager.OnSave -= Save;
    }
}
