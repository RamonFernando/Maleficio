
namespace Maleficio.Services
{
    public static class LootService
    {
        private static readonly Random _rng = new();

        /// <summary>
        /// Genera el loot tras derrotar a un enemigo.
        /// El tipo de enemigo determina la calidad del drop.
        /// GARANTIZA que siempre devuelve un item (nunca null).
        /// </summary>
        public static Item GenerateLoot(
            Enemy defeatedEnemy,
            List<Item> itemCatalog,
            List<Item> playerInventory)
        {
            Item? loot = null;

            // Caso especial: boss raro → drop mítico garantizado
            if (IsRareBoss(defeatedEnemy))
            {
                loot = itemCatalog
                    .Where(i => i.Rarity == "Mitico")
                    .OrderBy(_ => _rng.Next())
                    .FirstOrDefault();
            }
            // Boss normal → mejor objeto disponible (no mítico)
            else if (defeatedEnemy.IsBoss)
            {
                loot = itemCatalog
                    .Where(i => i.Rarity != "Mitico")
                    .OrderByDescending(i => i.Value)
                    .FirstOrDefault();
            }
            // Enemigo normal → loot común o raro
            else
            {
                loot = itemCatalog
                    .Where(i => i.Rarity == "Comun" || i.Rarity == "Raro")
                    .OrderBy(_ => _rng.Next())
                    .FirstOrDefault();
            }

            // Si no se encontró ningún item del tipo esperado, devolvemos uno aleatorio del catálogo completo
            // Esto garantiza que siempre se suelte un item equipable
            if (loot == null && itemCatalog.Any())
            {
                loot = itemCatalog
                    .OrderBy(_ => _rng.Next())
                    .First();
            }

            // Si aún así no hay items (caso extremo), creamos uno básico
            if (loot == null)
            {
                loot = new Item
                {
                    Id = 999,
                    Name = "Item Básico",
                    Type = "Arma",
                    Value = 1,
                    Rarity = "Comun"
                };
            }

            return loot;
        }

        /// <summary>
        /// Añade el objeto al inventario (permite varias copias de pociones, etc.).
        /// </summary>
        public static List<Item> AddItemToInventory(
            List<Item> inventory,
            Item newItem)
        {
            var list = inventory?.ToList() ?? new List<Item>();
            list.Add(newItem);
            return list;
        }

        /// <summary>
        /// Añade pociones de vida y/o maná que el enemigo suelta y se recogen automáticamente. Devuelve los nombres recogidos.
        /// </summary>
        public static List<string> AddAutoPotionDrops(Enemy enemy, List<Item> itemCatalog, List<Item> playerInventory)
        {
            var collected = new List<string>();
            var health = itemCatalog.Where(i => i.Type == "Poción").ToList();
            var mana = itemCatalog.Where(i => i.Type == "Poción de Mana").ToList();
            if (health.Any() && _rng.Next(0, 100) < 60)
            {
                var p = health.OrderBy(_ => _rng.Next()).First();
                playerInventory.Add(new Item { Id = p.Id, Name = p.Name, Type = p.Type, Value = p.Value, Rarity = p.Rarity });
                collected.Add(p.Name);
            }
            if (mana.Any() && _rng.Next(0, 100) < 50)
            {
                var p = mana.OrderBy(_ => _rng.Next()).First();
                playerInventory.Add(new Item { Id = p.Id, Name = p.Name, Type = p.Type, Value = p.Value, Rarity = p.Rarity });
                collected.Add(p.Name);
            }
            return collected;
        }

        /// <summary>
        /// Determina si el enemigo es el boss raro del juego.
        /// </summary>
        private static bool IsRareBoss(Enemy enemy)
        {
            return enemy.IsBoss && enemy.Name.Contains("Ancestral");
        }
    }
}
