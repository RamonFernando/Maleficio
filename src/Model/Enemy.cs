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

        /// <summary>Devuelve una copia del enemigo con vida al máximo (para resetear sala).</summary>
        public Enemy Clone()
        {
            return new Enemy
            {
                Id = Id,
                Name = Name,
                Health = MaxHealth,
                MaxHealth = MaxHealth,
                Attack = Attack,
                Type = Type,
                IsBoss = IsBoss,
                LevelMin = LevelMin
            };
        }
    }
}
