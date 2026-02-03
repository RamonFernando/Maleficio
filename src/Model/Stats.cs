namespace Maleficio
{
    public class Stats
    {
        public int TotalDamage { get; set; }
        public List<Enemy> DefeatedEnemies { get; set; } = new();
    }
}