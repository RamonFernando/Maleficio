namespace Maleficio
{
    public class Attack
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int BaseDamage { get; set; }
        public int ManaCost { get; set; }
        public int LevelRequired { get; set; } = 1;
        public string Type { get; set; } = string.Empty; // "Físico", "Mágico", "Especial"
        public string? EnemyTypeBonus { get; set; } // Tipo de enemigo al que hace más daño (ej: "No-Muerto")
        public int EnemyTypeBonusDamage { get; set; } = 0; // Daño extra contra ese tipo
    }
}
