using static Maleficio.Enemy;
using static Maleficio.Item;
using static Maleficio.Room;
using static Maleficio.Player;
using static Maleficio.Stats;
using static Maleficio.CatalogService;
using static Maleficio.DungeonGenerator;
using static Maleficio.JsonStorage;


namespace Maleficio
{
    public static class DungeonGenerator
    {
        private static readonly Random _rng = new();

        /// <summary>
        /// Genera el dungeon completo del juego Maleficio.
        /// Cada nivel se crea usando LINQ, sin bucles explícitos.
        /// </summary>
        public static List<Room> GenerateDungeon(
            List<Enemy> enemyCatalog,
            List<Item> itemCatalog)
        {
            const int totalLevels = 8;

            // Creamos los niveles del 1 al 8 usando Enumerable.Range
            return Enumerable.Range(1, totalLevels)
                .Select(level => new Room
                {
                    Id = level,

                    // Generamos enemigos según el nivel actual
                    Enemies = GenerateEnemiesForLevel(level, enemyCatalog),

                    // Generamos objetos según el nivel y la rareza
                    Items = GenerateItemsForLevel(level, itemCatalog)
                })
                .ToList();
        }

        /// <summary>
        /// Genera los enemigos de un nivel concreto.
        /// Incluye enemigos normales, boss obligatorios y un posible boss raro.
        /// </summary>
        private static List<Enemy> GenerateEnemiesForLevel(
            int level,
            List<Enemy> catalog)
        {
            // Enemigos normales disponibles para este nivel
            var normalEnemies = catalog
                .Where(e => !e.IsBoss && e.LevelMin <= level)
                .OrderBy(_ => _rng.Next()) // Aleatoriedad con LINQ
                .Take(level < 4 ? 2 : 3)   // Más enemigos a partir del nivel 4
                .ToList();

            // Boss obligatorio solo en niveles 4 y 8
            var mandatoryBoss = catalog
                .Where(e => e.IsBoss && e.LevelMin == level)
                .Take(1);

            // Boss raro: puede aparecer a partir del nivel 3 (10% probabilidad)
            bool spawnRareBoss = level >= 3 && _rng.Next(0, 100) < 10;
            bool spawnRareBossUp = level >= 6 && _rng.Next(0, 100) < 20;

            // Items raro: puede aparecer a partir del nivel 3 (10% probabilidad)
            bool spawnItemRareBoss = level == 3 && _rng.Next(0, 100) < 10;
            bool spawnItemRareBossUp = level == 6 && _rng.Next(0, 100) < 20;

            var rareBoss = spawnRareBoss
                ? catalog.Where(e => e.IsBoss && e.LevelMin == 3)
                : Enumerable.Empty<Enemy>();

            // Unimos enemigos normales + boss obligatorio + boss raro (si aparece)
            return normalEnemies
                .Concat(mandatoryBoss)
                .Concat(rareBoss)
                .ToList();
        }

        /// <summary>
        /// Genera los objetos que aparecen en un nivel.
        /// Los objetos míticos solo pueden aparecer en niveles altos.
        /// </summary>
        private static List<Item> GenerateItemsForLevel(
            int level,
            List<Item> catalog)
        {
            return catalog
                // Filtramos por rareza según el nivel
                .Where(item => item.Rarity != "Mitico" || level >= 8)
                .OrderBy(_ => _rng.Next()) // Selección aleatoria
                .Take(level < 4 ? 1 : 2)   // Más loot en niveles altos
                .ToList();
        }
    }
}
