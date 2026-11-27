public class Upgrade
{
    public string name;
    public string description;
    public int price;
    public int multiplier;
    public bool isPurchased = false;

    public Upgrade(string name, string description, int price, int multiplier)
    {
        this.name = name;
        this.description = description;
        this.price = price;
        this.multiplier = multiplier;
        this.isPurchased = false;
    }

}
