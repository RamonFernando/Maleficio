namespace Maleficio
{
    public static class CallPlayDungeon
    {
        // =========================
        // LOOP PRINCIPAL DEL DUNGEON
        // =========================
        public static void PlayDungeon(GameState gameState, List<Item> itemCatalog, List<Enemy> enemyCatalog)
        {
            Console.Clear();

            bool playerAbandoned = false;

            while (gameState.CurrentRoomIndex < gameState.Dungeon.Count &&
                gameState.Player.Health > 0)
            {
                var currentRoom = gameState.Dungeon[gameState.CurrentRoomIndex];

                Console.Clear();

                if (currentRoom.IsShop)
                {
                    // Sala de tienda
                    string shopTitle = currentRoom.ShopLevel == 2 ? "⭐ TIENDA PREMIUM ⭐" : "🏪 TIENDA";
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("╔════════════════════════════════════════════════╗");
                    Console.WriteLine($"║     HAS ENTRADO EN LA {shopTitle.PadRight(24)}║");
                    Console.WriteLine("╚════════════════════════════════════════════════╝\n");
                    Console.ResetColor();
                    Views.PrintKeyPressToContinue();
                    Console.Clear();

                    ResolveShop(currentRoom, gameState);

                    gameState.CurrentRoomIndex++;
                    SaveGame(gameState);
                    Console.Clear();
                    Console.WriteLine("\nSales de la tienda y continúas tu camino...");
                    PrintKeyPressToContinue();
                    Console.Clear();
                    continue;
                }

                // Sala de combate
                string roomLabel = $"SALA {currentRoom.CombatLevel}";
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("╔════════════════════════════════════════════════╗");
                Console.WriteLine($"║     🏰 HAS ENTRADO EN LA {roomLabel.PadRight(24)} 🏰      ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝\n");
                Console.ResetColor();

                Views.ShowRoomClue(currentRoom.CombatLevel);

                var enemiesOrdered = currentRoom.Enemies
                    .OrderByDescending(e => e.Health)
                    .ThenByDescending(e => e.Attack)
                    .Select((enemy, index) => new { Enemy = enemy, Index = index + 1 })
                    .ToList();

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("╔═══ ⚔ ENEMIGOS EN LA SALA ⚔ ════════════════════════╗");
                Console.ResetColor();

                enemiesOrdered.ForEach(e =>
                {
                    string bossIndicator = e.Enemy.IsBoss ? " 👑 BOSS" : "";
                    int displayHealth = Math.Max(0, e.Enemy.Health); // Asegurar que la vida nunca sea negativa
                    Console.WriteLine($"║ {e.Index}. {e.Enemy.Name} ({e.Enemy.Type}){bossIndicator}".PadRight(51) + "║");
                    Console.WriteLine($"║    ❤ Vida: {displayHealth}/{e.Enemy.MaxHealth} | ⚔ Ataque: {e.Enemy.Attack}".PadRight(51) + "║");
                    Console.WriteLine("╠" + new string('═', 49) + "╣");
                });
                Console.WriteLine("╚════════════════════════════════════════════════╝\n");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("Presiona cualquier tecla para comenzar el combate...");
                Console.WriteLine("I = Ver inventario | T = Ir a la tienda (nivel 1) | R = Sala de recuperación");
                Console.ResetColor();

                var key = Console.ReadKey(true);
                if (key.KeyChar.ToString().ToUpper() == "R")
                {
                    GameController.ResolveRecoveryRoom(gameState);
                    SaveGame(gameState);
                    Console.Clear();
                    continue;
                }
                if (key.KeyChar.ToString().ToUpper() == "T")
                {
                    var shop1 = gameState.Dungeon.FirstOrDefault(r => r.IsShop && r.ShopLevel == 1);
                    if (shop1 != null)
                    {
                        Console.Clear();
                        ResolveShop(shop1, gameState);
                        SaveGame(gameState);
                        Console.Clear();
                    }
                    // Vuelve a mostrar la sala y las opciones (no avanza de sala)
                    continue;
                }
                if (key.KeyChar.ToString().ToUpper() == "I")
                {
                    bool stayInInventory = true;
                    while (stayInInventory)
                    {
                        Console.Clear();
                        Views.ShowInventory(gameState.Player);
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("P. Usar poción (vida o maná) | Otra tecla: salir del inventario");
                        Console.ResetColor();
                        var k = Console.ReadKey(true);
                        if (k.KeyChar.ToString().ToUpper() == "P")
                        {
                            Console.Clear();
                            if (Views.UsePotionMenuOutsideCombat(gameState.Player))
                                SaveGame(gameState);
                            Views.PrintKeyPressToContinue();
                        }
                        else
                            stayInInventory = false;
                    }
                    Console.Clear();

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("╔════════════════════════════════════════════════╗");
                    Console.WriteLine($"║     🏰 HAS ENTRADO EN LA {roomLabel.PadRight(24)} 🏰      ║");
                    Console.WriteLine("╚════════════════════════════════════════════════╝\n");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"╔═══ ⚔ ENEMIGOS EN LA SALA {currentRoom.CombatLevel} ⚔ ════════════════════════╗");
                    Console.ResetColor();

                    enemiesOrdered.ForEach(e =>
                    {
                        string bossIndicator = e.Enemy.IsBoss ? " 👑 BOSS" : "";
                        int displayHealth = Math.Max(0, e.Enemy.Health); // Asegurar que la vida nunca sea negativa
                        Console.WriteLine($"║ {e.Index}. {e.Enemy.Name} ({e.Enemy.Type}){bossIndicator}".PadRight(51) + "║");
                        Console.WriteLine($"║    ❤ Vida: {displayHealth}/{e.Enemy.MaxHealth} | ⚔ Ataque: {e.Enemy.Attack}".PadRight(51) + "║");
                        Console.WriteLine("╠" + new string('═', 49) + "╣");
                    });
                    Console.WriteLine("╚════════════════════════════════════════════════╝\n");

                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("Presiona cualquier tecla para comenzar el combate...");
                    Console.WriteLine("I = Ver inventario | T = Ir a la tienda (nivel 1) | R = Sala de recuperación");
                    Console.ResetColor();
                    PrintKeyPressToContinue();
                    Console.Clear();
                }

                bool roomCompleted = ResolveRoom(currentRoom, gameState, itemCatalog, gameState.Dungeon);

                // Si el jugador huye: solo sale del combate y vuelve al menú (la sala NO se resetea).
                if (!roomCompleted)
                {
                    SaveGame(gameState);
                    Console.Clear();
                    Console.WriteLine("\nHuyes del combate y regresas al menú principal...");
                    PrintKeyPressToContinue();
                    Console.Clear();
                    playerAbandoned = true;
                    break;
                }

                gameState.CurrentRoomIndex++;
                SaveGame(gameState);

                Console.Clear();
                if (gameState.CurrentRoomIndex < gameState.Dungeon.Count)
                {
                    var nextRoom = gameState.Dungeon[gameState.CurrentRoomIndex];
                    if (!nextRoom.IsShop)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\n╔════════════════════════════════════════════════╗");
                        Console.WriteLine($"║   ✅ ¡SALA {currentRoom.CombatLevel} COMPLETADA! ✅          ║");
                        Console.WriteLine($"║   Avanzas a la SALA {nextRoom.CombatLevel}...              ║");
                        Console.WriteLine("╚════════════════════════════════════════════════╝");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"\n╔════════════════════════════════════════════════╗");
                        Console.WriteLine($"║   ✅ ¡SALA {currentRoom.CombatLevel} COMPLETADA! ✅          ║");
                        Console.WriteLine("║   Avanzas a la siguiente área...                ║");
                        Console.WriteLine("╚════════════════════════════════════════════════╝");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n╔════════════════════════════════════════════════╗");
                    Console.WriteLine($"║   ✅ ¡SALA {currentRoom.CombatLevel} COMPLETADA! ✅          ║");
                    Console.WriteLine("╚════════════════════════════════════════════════╝");
                    Console.ResetColor();
                }
                PrintKeyPressToContinue();
                Console.Clear();
            }

            if (!playerAbandoned)
            {
                EndGame(gameState);
            }
        }
    }
}