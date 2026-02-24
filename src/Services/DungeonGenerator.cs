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
        /// Genera el dungeon: 1 tienda inicial, salas 1-5, tienda premium (entre 5 y 6), salas 6-10.
        /// Total 12 etapas (10 de combate + 2 tiendas).
        /// </summary>
        public static List<Room> GenerateDungeon(
            List<Enemy> enemyCatalog,
            List<Item> itemCatalog)
        {
            var dungeon = new List<Room>();
            int id = 1;

            // Tienda inicial (objetos básicos)
            dungeon.Add(CreateShopRoom(id++, 1, itemCatalog));

            // Salas de combate 1 a 5
            foreach (int level in Enumerable.Range(1, 5))
            {
                dungeon.Add(new Room
                {
                    Id = id++,
                    CombatLevel = level,
                    Enemies = GenerateEnemiesForLevel(level, enemyCatalog),
                    Items = GenerateItemsForLevel(level, itemCatalog)
                });
            }

            // Tienda premium entre sala 5 y 6 (mejores objetos)
            dungeon.Add(CreateShopRoom(id++, 2, itemCatalog));

            // Salas de combate 6 a 10
            foreach (int level in Enumerable.Range(6, 5))
            {
                dungeon.Add(new Room
                {
                    Id = id++,
                    CombatLevel = level,
                    Enemies = GenerateEnemiesForLevel(level, enemyCatalog),
                    Items = GenerateItemsForLevel(level, itemCatalog)
                });
            }

            return dungeon;
        }

        /// <summary>
        /// Crea una sala de tienda con stock según nivel (1 = básica, 2 = premium + pociones baratas).
        /// </summary>
        private static Room CreateShopRoom(int id, int shopLevel, List<Item> itemCatalog)
        {
            List<ShopEntry> stock;
            if (shopLevel == 1)
            {
                stock = BuildShopStock(itemCatalog, new[] { "Comun", "Raro" }, valueMultiplier: 4, maxItems: 4);
                // Garantizar pociones de salud y maná siempre en tienda básica
                stock = EnsureShopHasPotions(stock, itemCatalog, shopLevel: 1);
            }
            else
            {
                stock = BuildShopStock(itemCatalog, new[] { "Raro", "Epico", "Mitico" }, valueMultiplier: 7, maxItems: 8);
                // Espada Legendaria: necesaria para el final verdadero. Siempre en tienda premium.
                var legendarySword = itemCatalog.FirstOrDefault(i => i.Name == "Espada Legendaria");
                if (legendarySword != null)
                {
                    stock = new List<ShopEntry> { new ShopEntry { Item = legendarySword, Price = 250 } }.Concat(stock).ToList();
                }
                // Garantizar pociones de salud y maná en tienda premium (baratas)
                stock = EnsureShopHasPotions(stock, itemCatalog, shopLevel: 2);
            }

            return new Room
            {
                Id = id,
                IsShop = true,
                ShopLevel = shopLevel,
                ShopStock = stock,
                Enemies = new List<Enemy>(),
                Items = new List<Item>()
            };
        }

        /// <summary>
        /// Asegura que la tienda tenga siempre pociones de salud y de maná (evita tiendas sin pociones).
        /// </summary>
        private static List<ShopEntry> EnsureShopHasPotions(List<ShopEntry> stock, List<Item> itemCatalog, int shopLevel)
        {
            bool hasHealthPotion = stock.Any(e => e.Item.Type == "Poción");
            bool hasManaPotion = stock.Any(e => e.Item.Type == "Poción de Mana");
            var extra = new List<ShopEntry>();
            if (!hasHealthPotion)
            {
                var health = itemCatalog.FirstOrDefault(i => i.Type == "Poción" && i.Rarity == "Comun");
                if (health != null)
                    extra.Add(new ShopEntry { Item = health, Price = shopLevel == 1 ? Math.Max(5, health.Value * 4) : Math.Max(5, health.Value * 2) });
            }
            if (!hasManaPotion)
            {
                var mana = itemCatalog.FirstOrDefault(i => i.Type == "Poción de Mana" && i.Rarity == "Comun");
                if (mana != null)
                    extra.Add(new ShopEntry { Item = mana, Price = shopLevel == 1 ? Math.Max(5, mana.Value * 4) : Math.Max(5, mana.Value * 2) });
            }
            // Tienda premium: añadir al menos una poción más de cada tipo (barata)
            if (shopLevel == 2 && extra.Count < 2)
            {
                var health = itemCatalog.FirstOrDefault(i => i.Type == "Poción" && i.Rarity == "Comun");
                var mana = itemCatalog.FirstOrDefault(i => i.Type == "Poción de Mana" && i.Rarity == "Comun");
                if (health != null && !extra.Any(e => e.Item.Type == "Poción"))
                    extra.Add(new ShopEntry { Item = health, Price = Math.Max(5, health.Value * 2) });
                if (mana != null && !extra.Any(e => e.Item.Type == "Poción de Mana"))
                    extra.Add(new ShopEntry { Item = mana, Price = Math.Max(5, mana.Value * 2) });
            }
            return stock.Concat(extra).ToList();
        }

        /// <summary>
        /// Construye el stock de una tienda: items del catálogo por rareza y precio = Value * multiplier.
        /// </summary>
        private static List<ShopEntry> BuildShopStock(
            List<Item> catalog,
            string[] rarities,
            int valueMultiplier,
            int maxItems)
        {
            return catalog
                .Where(i => rarities.Contains(i.Rarity))
                .OrderBy(_ => _rng.Next())
                .Take(maxItems)
                .Select(item => new ShopEntry
                {
                    Item = item,
                    Price = Math.Max(5, item.Value * valueMultiplier)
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
            // Enemigos normales disponibles para este nivel (excluimos al Archi-Enemigo del pool normal porque tiene lógica especial)
            var normalPool = catalog.Where(e => !e.IsBoss && e.LevelMin <= level && !e.Name.Contains("Archi-Enemigo", StringComparison.OrdinalIgnoreCase));
            // Todas las salas: 3 enemigos normales. Salas 5, 8 y 10 además tienen boss obligatorio.
            var normalEnemies = normalPool
                .OrderBy(_ => _rng.Next())
                .Take(3)
                .ToList();

            // Boss obligatorio inmediato solo en sala 8.
            // En sala 5 y 10 el boss aparece después de limpiar la sala.
            var mandatoryBoss = level == 8
                ? catalog.Where(e => e.IsBoss && e.LevelMin == 8).Take(1)
                : Enumerable.Empty<Enemy>();

            // Boss raro: solo a partir de la sala 5 (10% en 5-7, 20% en 6+)
            bool spawnRareBoss = level >= 5 && _rng.Next(0, 100) < 10;
            bool spawnRareBossUp = level >= 6 && _rng.Next(0, 100) < 20;

            // Items raro: puede aparecer a partir del nivel 3 (10% probabilidad)
            bool spawnItemRareBoss = level == 3 && _rng.Next(0, 100) < 10;
            bool spawnItemRareBossUp = level == 6 && _rng.Next(0, 100) < 20;

            var rareBoss = spawnRareBoss
                ? catalog.Where(e => e.IsBoss && e.LevelMin == 4)
                : Enumerable.Empty<Enemy>();

            // Archi-Enemigo: puede aparecer en cualquier nivel con 10% probabilidad, pero en sala 10 es garantizado (justo antes del boss final)
            bool spawnArchiEnemy = level == 10 || (level < 10 && _rng.Next(0, 100) < 10);
            var archiEnemy = spawnArchiEnemy
                ? catalog.Where(e => e.Name.Contains("Archi-Enemigo", StringComparison.OrdinalIgnoreCase)).Take(1)
                : Enumerable.Empty<Enemy>();

            // Unimos enemigos normales + boss obligatorio + boss raro + archienemigo (si aplica)
            // y clonamos para que cada sala tenga instancias independientes con vida completa.
            return normalEnemies
                .Concat(mandatoryBoss)
                .Concat(rareBoss)
                .Concat(archiEnemy)
                .Select(e => e.Clone())
                .ToList();
        }

        /// <summary>
        /// Devuelve enemigos clonados para un nivel (vida llena). Para resetear la sala al huir.
        /// </summary>
        public static List<Enemy> GetClonedEnemiesForLevel(int level, List<Enemy> enemyCatalog)
        {
            var enemies = GenerateEnemiesForLevel(level, enemyCatalog);
            return enemies.Select(e => e.Clone()).ToList();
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
