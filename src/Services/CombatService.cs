
namespace Maleficio.Services
{
    public static class CombatService
    {
        /// <summary>
        /// Calcula el daño total del jugador usando LINQ.
        /// Se tienen en cuenta armas, pociones y modificadores por tipo de enemigo.
        /// </summary>
        public static int CalculatePlayerDamage(
            Player player,
            Enemy enemy)
        {
            int weaponDamage = player.Inventory
                .Where(i => i.Type == "Arma")
                .Sum(i => i.Value);

            int potionBonus = player.Inventory.Any(i => i.Type == "Poción") ? 2 : 0;

            int typeModifier = enemy.Type switch
            {
                "Orco" => -1,
                "No-Muerto" => 2,
                "Bestia" => 1,
                _ => 0
            };

            int totalDamage = player.Attack + weaponDamage + potionBonus + typeModifier;

            return Math.Max(totalDamage, 1);
        }


        /// <summary>
        /// Aplica el daño al enemigo y devuelve si ha sido derrotado.
        /// </summary>
        public static bool ApplyDamageToEnemy(
            Enemy enemy,
            int damage)
        {
            enemy.Health -= damage;
            return enemy.Health <= 0;
        }

        /// <summary>
        /// Calcula el daño recibido por el jugador.
        /// </summary>
        public static int CalculateEnemyDamage(Enemy enemy, Player player, bool defending)
        {
            int defenseBonus = CalculateDefenseBonus(player.Inventory);
            int reducedDamage = enemy.Attack - (player.Defense + defenseBonus);

            if (defending)
            {
                reducedDamage /= 2; // Mitad de daño si está defendiendo
            }

            return Math.Max(reducedDamage, 2); // Evitamos que el daño sea negativo
        }

        /// <summary>
        /// Aplica el daño al jugador.
        /// </summary>
        public static bool ApplyDamageToPlayer(
            Player player,
            int damage)
        {
            player.Health -= damage;
            return player.Health <= 0;
        }

        public static int CalculateDefenseBonus(List<Item> inventory)
        {
            return inventory
                .Where(i => i.Type == "Armadura")
                .Sum(i => i.Value);
        }

        public static bool TryHeal(Player player)
        {
            var potion = player.Inventory
                .FirstOrDefault(i => i.Type == "Poción");

            if (potion == null) return false;

            player.Health += potion.Value;
            player.Inventory.Remove(potion);

            return true;
        }

        public static bool TryEscape()
        {
            return Random.Shared.Next(0, 100) < 40; // 40% de éxito
        }

        public static void GainExperience(Player player, Enemy enemy)
        {
            int xpGained = enemy.IsBoss ? 25 : 10;

            player.Experience += xpGained;

            if (player.Experience >= 100)
            {
                player.Experience -= 100;
                LevelUp(player);
            }
        }
        private static void LevelUp(Player player)
        {
            player.Level++;

            player.Health += 10;
            player.Attack += 2;
            player.Defense += 1;

            Console.WriteLine("\n¡HAS SUBIDO DE NIVEL!");
            Console.WriteLine($"Nivel actual: {player.Level}");
            Console.WriteLine("Tus estadísticas han mejorado.");
        }

    }
}
