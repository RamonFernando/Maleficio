
namespace Maleficio.Services
{
    public static class LootService
    {
        private static readonly Random _rng = new();

        /// <summary>
        /// Genera el loot tras derrotar a un enemigo.
        /// El tipo de enemigo determina la calidad del drop.
        /// </summary>
        public static Item? GenerateLoot(
            Enemy defeatedEnemy,
            List<Item> itemCatalog,
            List<Item> playerInventory)
        {
            // Caso especial: boss raro → drop mítico garantizado
            if (IsRareBoss(defeatedEnemy))
            {
                return itemCatalog
                    .Where(i => i.Rarity == "Mitico")
                    .OrderBy(_ => _rng.Next())
                    .FirstOrDefault();
            }

            // Boss normal → mejor objeto disponible (no mítico)
            if (defeatedEnemy.IsBoss)
            {
                return itemCatalog
                    .Where(i => i.Rarity != "Mythic")
                    .MaxBy(i => i.Value);
            }

            // Enemigo normal → loot común o raro
            return itemCatalog
                .Where(i => i.Rarity == "Common" || i.Rarity == "Rare")
                .OrderBy(_ => _rng.Next())
                .FirstOrDefault();
        }

        /// <summary>
        /// Añade el objeto al inventario evitando duplicados.
        /// </summary>
        public static List<Item> AddItemToInventory(
            List<Item> inventory,
            Item newItem)
        {
            return inventory
                .Append(newItem)
                .DistinctBy(i => i.Name)
                .ToList();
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
