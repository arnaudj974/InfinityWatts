public class Upgrade
{
    public string name;
    public string description;
    public double price;
    public double multiplier;
    public bool isPurchased = false;

    public Upgrade(string name, string description, double price, double multiplier)
    {
        this.name = name;
        this.description = description;
        this.price = price;
        this.multiplier = multiplier;
        this.isPurchased = false;
    }

}
