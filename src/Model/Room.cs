namespace Maleficio
{
    /// <summary>Entrada de tienda: item + precio en oro.</summary>
    public class ShopEntry
    {
        public Item Item { get; set; } = new();
        public int Price { get; set; }
    }

    public class Room
    {
        public int Id { get; set; }
        public List<Enemy> Enemies { get; set; } = new();
        public List<Item> Items { get; set; } = new();

        /// <summary>Si true, la sala es una tienda (sin enemigos).</summary>
        public bool IsShop { get; set; }
        /// <summary>1 = tienda básica, 2 = tienda premium (entre sala 5 y 6).</summary>
        public int ShopLevel { get; set; }
        /// <summary>Stock de la tienda (solo si IsShop).</summary>
        public List<ShopEntry> ShopStock { get; set; } = new();
        /// <summary>Número de sala de combate 1-10 para mostrar "Sala N".</summary>
        public int CombatLevel { get; set; }
    }
}