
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
        /// Calcula el daño de un ataque específico del jugador.
        /// </summary>
        public static int CalculateAttackDamage(
            Player player,
            Attack attack,
            Enemy enemy)
        {
            int weaponDamage = player.Inventory
                .Where(i => i.Type == "Arma")
                .Sum(i => i.Value);

            int baseDamage = player.Attack + weaponDamage + attack.BaseDamage;

            // Bonus por tipo de enemigo si el ataque tiene uno
            int typeBonus = 0;
            if (!string.IsNullOrEmpty(attack.EnemyTypeBonus) && 
                enemy.Type == attack.EnemyTypeBonus)
            {
                typeBonus = attack.EnemyTypeBonusDamage;
            }

            // Modificador general por tipo de enemigo (solo para ataques físicos básicos)
            int typeModifier = 0;
            if (attack.Type == "Físico" && attack.BaseDamage == 0)
            {
                typeModifier = enemy.Type switch
                {
                    "Orco" => -1,
                    "No-Muerto" => 2,
                    "Bestia" => 1,
                    _ => 0
                };
            }

            int totalDamage = baseDamage + typeBonus + typeModifier;

            return Math.Max(totalDamage, 1);
        }

        /// <summary>
        /// Verifica si el jugador puede usar un ataque (tiene suficiente mana y nivel)
        /// </summary>
        public static bool CanUseAttack(Player player, Attack attack)
        {
            return player.Mana >= attack.ManaCost && 
                   player.Level >= attack.LevelRequired &&
                   player.LearnedAttacks.Any(a => a.Id == attack.Id);
        }


        /// <summary>
        /// Aplica el daño al enemigo y devuelve si ha sido derrotado.
        /// </summary>
        public static bool ApplyDamageToEnemy(
            Enemy enemy,
            int damage)
        {
            enemy.Health -= damage;
            // Asegurar que la vida nunca sea negativa
            if (enemy.Health < 0)
            {
                enemy.Health = 0;
            }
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

        /// <summary>XP necesaria para pasar del nivel actual al siguiente.</summary>
        private static int ExperienceRequiredForLevel(int level)
        {
            return 30 + level * 20; // 50 para nivel 2, 70 para 3, 90 para 4...
        }

        public static void GainExperience(Player player, Enemy enemy)
        {
            int xpGained = enemy.IsBoss ? 40 : (10 + enemy.LevelMin * 3);

            player.Experience += xpGained;

            while (player.Experience >= ExperienceRequiredForLevel(player.Level))
            {
                player.Experience -= ExperienceRequiredForLevel(player.Level);
                LevelUp(player);
            }
        }
        private static void LevelUp(Player player)
        {
            player.Level++;

            player.Health += 10;
            player.MaxHealth += 10;
            player.Attack += 2;
            player.Defense += 1;
            player.Mana += 5;
            player.MaxMana += 5;

            Console.WriteLine("\n¡HAS SUBIDO DE NIVEL!");
            Console.WriteLine($"Nivel actual: {player.Level}");
            Console.WriteLine("Tus estadísticas han mejorado.");

            // Aprender nuevos ataques disponibles para este nivel
            var attacksCatalog = CatalogService.GetAttacksCatalog();
            var newAttacks = attacksCatalog
                .Where(a => a.LevelRequired == player.Level && 
                           !player.LearnedAttacks.Any(la => la.Id == a.Id))
                .ToList();

            if (newAttacks.Any())
            {
                Console.WriteLine("\n¡Has aprendido nuevos ataques!");
                foreach (var attack in newAttacks)
                {
                    player.LearnedAttacks.Add(attack);
                    Console.WriteLine($"  • {attack.Name} - {attack.Description}");
                }
            }
        }

    }
}
