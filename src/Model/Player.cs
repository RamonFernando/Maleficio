namespace Maleficio
{
    public class Player
{
    public int Level { get; set; } = 1;
    public int Experience { get; set; } = 0;

    public int Health { get; set; } = 50;

    public int MaxHealth { get; set; } = 50;
    public int Attack { get; set; } = 5;
    public int Defense { get; set; } = 2;
    public int Mana { get; set; } = 20;
    public int MaxMana { get; set; } = 20;
    /// <summary>Oro para comprar en tiendas.</summary>
    public int Gold { get; set; } = 80;

    public List<Item> Inventory { get; set; } = new();
    public List<Attack> LearnedAttacks { get; set; } = new();
}
public class PlayerEnemy
{
    public string Name { get; set; } = string.Empty;
    public int Level { get; set; } = 1;

    public int Health { get; set; } = 50;

    public int MaxHealth { get; set; } = 50;
    public int Attack { get; set; } = 5;
    public int Defense { get; set; } = 2;

    public string Type { get; set; } = string.Empty;
}

}