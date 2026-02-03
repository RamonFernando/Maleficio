namespace Maleficio
{
    public class Enemy
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int Attack { get; set; }
        public string Type { get; set; } = string.Empty;
        // Ej: "Orco", "No-Muerto", "Bestia"

        public bool IsBoss { get; set; } = false;
        public int LevelMin { get; set; } = 1;
        // public int LevelMax { get; set; } = 10;
    }
}
