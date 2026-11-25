using System.Collections.Generic;

public class Generator
{
    //public string[] generator = new string[] { "Pédale" , "Groupe électrogène" , "Panneau solaire" , "Éolienne" , "Barrage" , "Centre biofuel" , "Centrale nucléaire" };
    public string name;
    public double price;
    public double baseProduction;
    public bool isUnlocked = false;
    public List<Upgrade> upgrade = new List<Upgrade>();

    public Generator(string name, double price, double baseProduction)
    {
        this.name = name;
        this.price = price;
        this.baseProduction = baseProduction;
    }
    
    public double GetProduction()
    {
        double totalMultiplier = 1.0;

        foreach (Upgrade u in upgrade)
        {
            if (u.isPurchased)
            {
                totalMultiplier *= u.multiplier;
            }
        }
        return baseProduction * totalMultiplier;
    }
}
