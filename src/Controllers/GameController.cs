namespace Maleficio
{
    public static class GameController
    {
        // =========================
        // RESOLUCIÓN DE SALA
        // Devuelve:
        // true  -> sala completada (sin enemigos)
        // false -> el jugador huye
        // =========================
        public static bool ResolveRoom(
            Room room,
            GameState gameState,
            List<Item> itemCatalog)
        {
            while (room.Enemies.Any() && gameState.Player.Health > 0)
            {
                bool defending = false;

                // ✅ PDF: el jugador elige enemigo (ordenados por vida DESC con LINQ)
                var enemiesOrdered = room.Enemies
                    .OrderByDescending(e => e.Health)
                    .ToList();

                Console.Clear();

                Console.WriteLine("=== ENEMIGOS EN LA SALA (vida desc) ===\n");
                for (int i = 0; i < enemiesOrdered.Count; i++)
                {
                    var e = enemiesOrdered[i];
                    Console.WriteLine($"{i + 1}. {e.Name} ({e.Type}) Vida: {e.Health}/{e.MaxHealth}");
                }

                Console.Write("\nElige un enemigo por número: ");
                if (!TryParseInput(Console.ReadLine(), 1, enemiesOrdered.Count, out int enemyChoice))
                {
                    Console.WriteLine("Selección inválida.");
                    Views.PrintKeyPressToContinue();
                    continue;
                }

                var enemy = enemiesOrdered[enemyChoice - 1];

                Console.Clear();

                // ✅ Mostrar barras
                Views.DrawHealthBar(enemy.Name, enemy.Health, enemy.MaxHealth);
                Views.DrawHealthBar("Jugador", gameState.Player.Health, gameState.Player.MaxHealth);

                // ✅ Menú real que tienes en Views
                Views.ShowMenuCombat();

                string? option = Console.ReadLine();

                // Mantengo tu validación (pero con TryParseInput para no inventar nada)
                if (!TryParseInput(option, 1, 4, out int action))
                {
                    // Soportas el 0 para salir (tu código lo tenía)
                    if (option != null && option.Trim() == "0")
                    {
                        Console.WriteLine("Saliendo del juego...");
                        JsonStorage.DeleteSave();
                        Views.PrintKeyPressToContinue();
                        Environment.Exit(0);
                    }

                    Console.WriteLine("Opción no válida.");
                    Views.PrintKeyPressToContinue();
                    continue;
                }

                switch (action)
                {
                    case 1: // ATACAR
                    {
                        int damage = CombatService.CalculatePlayerDamage(gameState.Player, enemy);

                        Console.WriteLine($"Atacas a {enemy.Name} y le haces {damage} de daño.");

                        // ✅ PDF: estadísticas de daño total (Sum luego)
                        gameState.Stats.TotalDamage += damage;

                        if (CombatService.ApplyDamageToEnemy(enemy, damage))
                        {
                            Console.WriteLine($"Has derrotado a {enemy.Name}.");

                            gameState.Stats.DefeatedEnemies.Add(enemy);

                            // ✅ Loot (tu LootService real)
                            var loot = LootService.GenerateLoot(enemy, itemCatalog, gameState.Player.Inventory);

                            if (loot != null)
                            {
                                gameState.Player.Inventory =
                                    LootService.AddItemToInventory(gameState.Player.Inventory, loot);

                                Console.WriteLine($"Obtienes: {loot.Name}");
                            }

                            room.Enemies.Remove(enemy);
                            Views.PrintKeyPressToContinue();
                            continue;
                        }

                        break;
                    }

                    case 2: // DEFENDER
                        Console.WriteLine("Te preparas para defenderte.");
                        defending = true;
                        break;

                    case 3: // USAR POCIÓN
                        if (CombatService.TryHeal(gameState.Player))
                            Console.WriteLine("Te has curado usando una poción.");
                        else
                            Console.WriteLine("No tienes pociones.");
                        break;

                    case 4: // HUIR
                        if (CombatService.TryEscape())
                        {
                            Console.WriteLine("Has conseguido huir de la sala.");
                            Views.PrintKeyPressToContinue();
                            return false; // ✅ importante para que NO avance sala luego
                        }
                        else
                        {
                            Console.WriteLine("No has podido huir.");
                        }
                        break;
                }

                // =========================
                // TURNO DEL ENEMIGO (si sigue vivo)
                // =========================
                if (enemy.Health > 0)
                {
                    int enemyDamage = CombatService.CalculateEnemyDamage(enemy, gameState.Player, defending);
                    gameState.Player.Health -= enemyDamage;

                    Console.WriteLine($"{enemy.Name} te ataca y te hace {enemyDamage} de daño.");

                    if (gameState.Player.Health <= 0)
                    {
                        Console.WriteLine("Has sido derrotado...");
                        Views.PrintKeyPressToContinue();
                        return true;
                    }
                }

                Views.PrintKeyPressToContinue();
            }

            // Si sale del while es porque no hay enemigos o el jugador cayó
            return true;
        }
    }
}
