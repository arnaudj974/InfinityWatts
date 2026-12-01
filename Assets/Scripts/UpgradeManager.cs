using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    public int upgradeIndex = 0;
    public string upgradeName;
    public string description;
    public int price;
    string s_lvl = "UpgradeGenIndex";
    TextMeshProUGUI upgradeInfo;
    Button button;
    Elec elecScript;
    Money money;

    private void Awake()
    {
        elecScript = FindFirstObjectByType<Elec>();
        button = GameObject.FindGameObjectWithTag("Buttonelec").GetComponent<Button>();
        upgradeInfo = button.transform.GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        money = FindFirstObjectByType<Money>();
        button.onClick.AddListener(() => UpgradeBonus(false));
        UpgradeButton(0);
    }
    private void Update()
    {
        button.interactable = (money.GetMoney() >= price && Generator.genLvl*8 > upgradeIndex) ? true : false;
    }
    public void UpgradeBonus(bool free)
    {
        if (free || money.Buy(price)) UpgradeButton(upgradeIndex + 1);
    }

    public int GetIndex()
    {
        return upgradeIndex;
    }
    public void SetIndex(int i)
    {
        upgradeIndex = i*8;
        UpgradeButton(upgradeIndex);
        elecScript.SetMult(1f);
    }
    public void UpgradeButton(int i)
    {
        switch (i)
        {
            case 0:
                upgradeName = "Selle ergonomique";
                description = "Améliore le confort et permet de pédaler plus longtemps.";
                price = 72;
                break;

            case 1:
                elecScript.SetMult(1.2f);
                upgradeName = "Pédalier renforcé";
                description = "Réduit les pertes mécaniques.";
                price = 88;
                break;

            case 2:
                elecScript.SetMult(1.4f);
                upgradeName = "Batterie plus performante";
                description = "La batterie stock plus d'énergie";
                price = 100;
                break;

            case 3:
                upgradeName = "Barres énergétiques";
                description = "";
                price = 130;
                elecScript.SetBattery(3);
                break;

            case 4:
                elecScript.SetMult(1.6f);
                upgradeName = "Transmission optimisée";
                description = "Améliore le rendement du pédalage.";
                price = 160;
                break;

            case 5:
                elecScript.SetMult(1.8f);
                upgradeName = "Alternateur amélioré";
                description = "Transforme plus efficacement le mouvement en électricité.";
                price = 220;
                break;

            case 6:
                elecScript.SetMult(2f);
                upgradeName = "Double pédalier";
                description = "Permet à deux personnes de pédaler simultanément.";
                price = 540;
                break;

            case 7:
                elecScript.SetMult(2.4f);
                upgradeName = "Générateur haute performance";
                description = "Améliore le rendement global de l'installation.";
                price = 1000;
                break;

            case 8:
                elecScript.SetMult(3f);
                upgradeName = "Filtre à air performant";
                description = "Améliore le fonctionnement du moteur.";
                price = 390;
                break;

            case 9:
                elecScript.SetMult(1.2f);
                upgradeName = "Injection optimisée";
                description = "Améliore la combustion.";
                price = 480;
                break;

            case 10:
                elecScript.SetMult(1.4f);
                upgradeName = "Batterie plus performante";
                description = "La batterie stock plus d'énergie";
                price = 560;
                break;

            case 11:
                upgradeName = "Refroidissement renforcé";
                description = "Limite les pertes liées à la chaleur.";
                price = 640;
                elecScript.SetBattery(3);
                break;

            case 12:
                elecScript.SetMult(1.6f);
                upgradeName = "Alternateur amélioré";
                description = "Augmente le rendement électrique.";
                price = 780;
                break;

            case 13:
                elecScript.SetMult(1.8f);
                upgradeName = "Régulateur de tension";
                description = "Stabilise la production électrique.";
                price = 1000;
                break;

            case 14:
                elecScript.SetMult(2f);
                upgradeName = "Isolation thermique";
                description = "Réduit les pertes de chaleur.";
                price = 2600;
                break;

            case 15:
                elecScript.SetMult(2.4f);
                upgradeName = "Moteur nouvelle génération";
                description = "Améliore le rendement global.";
                price = 4900;
                break;

            case 16:
                elecScript.SetMult(3f);
                upgradeName = "Panneaux monocristallins";
                description = "Améliorent le rendement des cellules.";
                price = 2400;
                break;

            case 17:
                elecScript.SetMult(1.2f);
                upgradeName = "Nettoyage automatique";
                description = "Évite l'accumulation de poussière.";
                price = 2900;
                break;

            case 18:
                elecScript.SetMult(1.4f);
                upgradeName = "Batterie plus performante";
                description = "La batterie stock plus d'énergie";
                price = 4500;
                break;

            case 19:
                upgradeName = "Onduleur performant";
                description = "Réduit les pertes de conversion.";
                price = 6500;
                elecScript.SetBattery(3);
                break;

            case 20:
                elecScript.SetMult(1.6f);
                upgradeName = "Orientation motorisée";
                description = "Suit la position du soleil.";
                price = 7900;
                break;

            case 21:
                elecScript.SetMult(1.8f);
                upgradeName = "Cellules photovoltaïques haute performance";
                description = "Augmentent la production par panneau.";
                price = 10000;
                break;

            case 22:
                elecScript.SetMult(2f);
                upgradeName = "Système de refroidissement";
                description = "Limite les pertes dues à la chaleur.";
                price = 26000;
                break;

            case 23:
                elecScript.SetMult(2.4f);
                upgradeName = "Panneaux bifaciaux";
                description = "Captent également une partie de la lumière réfléchie au dos.";
                price = 49000;
                break;

            case 24:
                elecScript.SetMult(3f);
                upgradeName = "Pales optimisées";
                description = "Améliorent la captation du vent.";
                price = 24000;
                break;

            case 25:
                elecScript.SetMult(1.2f);
                upgradeName = "Mât surélevé";
                description = "Permet d'accéder à des vents plus réguliers.";
                price = 29000;
                break;

            case 26:
                elecScript.SetMult(1.4f);
                upgradeName = "Batterie plus performante";
                description = "La batterie stock plus d'énergie";
                price = 36000;
                break;

            case 27:
                upgradeName = "Système d'orientation automatique";
                description = "Dirige l'éolienne face au vent.";
                price = 43000;
                elecScript.SetBattery(3);
                break;

            case 28:
                elecScript.SetMult(1.6f);
                upgradeName = "Multiplicateur de vitesse";
                description = "Adapte la rotation au générateur.";
                price = 53000;
                break;

            case 29:
                elecScript.SetMult(1.8f);
                upgradeName = "Générateur amélioré";
                description = "Augmente le rendement électrique.";
                price = 69000;
                break;

            case 30:
                elecScript.SetMult(2f);
                upgradeName = "Pales nouvelle génération";
                description = "Améliorent les performances aérodynamiques.";
                price = 170000;
                break;

            case 31:
                elecScript.SetMult(2.4f);
                upgradeName = "Éolienne offshore";
                description = "Installation en mer bénéficiant de vents plus réguliers.";
                price = 320000;
                break;

            case 32:
                elecScript.SetMult(3f);
                upgradeName = "Grilles filtrantes";
                description = "Empêchent les débris d'atteindre les turbines.";
                price = 130000;
                break;

            case 33:
                elecScript.SetMult(1.2f);
                upgradeName = "Conduites optimisées";
                description = "Réduisent les pertes de charge.";
                price = 150000;
                break;

            case 34:
                elecScript.SetMult(1.4f);
                upgradeName = "Batterie plus performante";
                description = "La batterie stock plus d'énergie";
                price = 190000;
                break;

            case 35:
                upgradeName = "Turbine améliorée";
                description = "Augmente le rendement hydraulique.";
                price = 240000;
                elecScript.SetBattery(3);
                break;

            case 36:
                elecScript.SetMult(1.6f);
                upgradeName = "Alternateur nouvelle génération";
                description = "Améliore la conversion électrique.";
                price = 290000;
                break;

            case 37:
                elecScript.SetMult(1.8f);
                upgradeName = "Système de régulation du débit";
                description = "Optimise le fonctionnement des turbines.";
                price = 390000;
                break;

            case 38:
                elecScript.SetMult(2f);
                upgradeName = "Turbines supplémentaires";
                description = "Permettent d'exploiter davantage le débit disponible.";
                price = 980000;
                break;

            case 39:
                elecScript.SetMult(2.4f);
                upgradeName = "Automatisation du barrage";
                description = "Optimise la production selon les conditions hydrauliques.";
                price = 1800000;
                break;

            case 40:
                elecScript.SetMult(3f);
                upgradeName = "Collecte des déchets";
                description = "Augmente les matières premières disponibles.";
                price = 880000;
                break;

            case 41:
                elecScript.SetMult(1.2f);
                upgradeName = "Tri automatisé";
                description = "Améliore la qualité des matières organiques.";
                price = 1100000;
                break;

            case 42:
                elecScript.SetMult(1.4f);
                upgradeName = "Batterie plus performante";
                description = "La batterie stock plus d'énergie";
                price = 1600000;
                break;

            case 43:
                upgradeName = "Broyeur industriel";
                description = "Facilite le traitement des déchets.";
                price = 2300000;
                elecScript.SetBattery(3);
                break;

            case 44:
                elecScript.SetMult(1.6f);
                upgradeName = "Digesteur agrandi";
                description = "Augmente la capacité de production de biogaz.";
                price = 2800000;
                break;

            case 45:
                elecScript.SetMult(1.8f);
                upgradeName = "Chauffage optimisé";
                description = "Améliore les conditions de fermentation.";
                price = 3800000;
                break;

            case 46:
                elecScript.SetMult(2f);
                upgradeName = "Récupération du biogaz";
                description = "Limite les pertes de gaz produit.";
                price = 9500000;
                break;

            case 47:
                elecScript.SetMult(2.4f);
                upgradeName = "Cogénération";
                description = "Produit simultanément de l'électricité et de la chaleur utile.";
                price = 18000000;
                break;

            case 48:
                elecScript.SetMult(3f);
                upgradeName = "Turbine haute performance";
                description = "Améliore la conversion de la vapeur en énergie mécanique.";
                price = 8600000;
                break;

            case 49:
                elecScript.SetMult(1.2f);
                upgradeName = "Alternateur nouvelle génération";
                description = "Améliore la production électrique.";
                price = 10000000;
                break;

            case 50:
                elecScript.SetMult(1.4f);
                upgradeName = "Batterie plus performante";
                description = "La batterie stock plus d'énergie";
                price = 15000000;
                break;

            case 51:
                upgradeName = "Échangeurs thermiques améliorés";
                description = "Optimisent les transferts de chaleur.";
                price = 20000000;
                elecScript.SetBattery(3);
                break;

            case 52:
                elecScript.SetMult(1.6f);
                upgradeName = "Circuit de refroidissement optimisé";
                description = "Améliore l'efficacité du refroidissement.";
                price = 25000000;
                break;

            case 53:
                elecScript.SetMult(1.8f);
                upgradeName = "Système de récupération thermique";
                description = "Valorise davantage la chaleur disponible.";
                price = 33000000;
                break;

            case 54:
                elecScript.SetMult(2f);
                upgradeName = "Turbine à haut rendement";
                description = "Réduit les pertes lors de la conversion énergétique.";
                price = 83000000;
                break;

            case 55:
                elecScript.SetMult(2.4f);
                upgradeName = "Modernisation complète";
                description = "Améliore le rendement global de la centrale.";
                price = 150000000;
                break;

            case 56:
                upgradeName = "Amélioration Max atteinte";
                elecScript.SetMult(3f);
                break;

            default:
                return;
        }
        upgradeIndex = i;
        upgradeInfo.text = $"{upgradeName}\r\n{description}\r\n{price.ToString("N0", new CultureInfo("fr-FR"))} €";
    }

    void Save()
    {
        SaveManager.Instance.SetValue(s_lvl, upgradeIndex);
    }

    void Load()
    {
        while (upgradeIndex < SaveManager.Instance.GetValue(s_lvl))
        {
            UpgradeBonus(true);
        }
    }

    void OnEnable()
    {
        SaveManager.OnLoad += Load;
        SaveManager.OnSave += Save;
    }

    void OnDisable()
    {
        SaveManager.OnLoad -= Load;
        SaveManager.OnSave -= Save;
    }
}