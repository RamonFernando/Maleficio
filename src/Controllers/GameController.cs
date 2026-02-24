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
            List<Item> itemCatalog,
            List<Room> dungeon)
        {
            // Limpiar enemigos muertos al inicio (por si se cargó desde guardado con enemigos a 0)
            room.Enemies.RemoveAll(e => e.Health <= 0);
            
            // Si no hay enemigos vivos, la sala ya está completada
            if (!room.Enemies.Any(e => e.Health > 0))
            {
                return true; // Sala completada
            }

            // Bucle principal: mientras haya enemigos con vida > 0 en la sala y el jugador esté vivo
            while (room.Enemies.Any(e => e.Health > 0) && gameState.Player.Health > 0)
            {
                // Eliminar enemigos con vida <= 0 de la lista (por si acaso)
                room.Enemies.RemoveAll(e => e.Health <= 0);
                
                // Si ya no quedan enemigos, salir del bucle
                if (!room.Enemies.Any())
                    break;

                // Seleccionar enemigo (solo si hay múltiples enemigos)
                Enemy? selectedEnemy = null;
                
                if (room.Enemies.Count > 1)
                {
                    // Mostrar menú de selección de enemigos (solo los que tienen vida > 0)
                    var enemiesOrdered = room.Enemies
                        .Where(e => e.Health > 0)
                        .OrderByDescending(e => e.Health)
                        .ToList();

                    // Si no hay enemigos con vida > 0, salir
                    if (!enemiesOrdered.Any())
                        break;

                    Console.Clear();

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"╔════════════════════════════════════════════════╗");
                    Console.WriteLine($"║   ⚔ ENEMIGOS EN LA SALA {room.CombatLevel} ⚔              ║");
                    Console.WriteLine("╚════════════════════════════════════════════════╝\n");
                    Console.ResetColor();

                    // Mostrar enemigos con arte ASCII usando LINQ
                    enemiesOrdered
                        .Select((enemy, index) => new { Enemy = enemy, Index = index + 1 })
                        .ToList()
                        .ForEach(e =>
                        {
                            Console.ForegroundColor = e.Enemy.IsBoss ? ConsoleColor.Magenta : ConsoleColor.Yellow;
                            Console.WriteLine($"╔═══ {e.Index}. {e.Enemy.Name} ({e.Enemy.Type}) ════════════════════════╗");
                            Console.ResetColor();
                            Console.WriteLine(AsciiArtService.GetEnemyArt(e.Enemy));
                            Console.ForegroundColor = ConsoleColor.Cyan;
                            int displayHealth = Math.Max(0, e.Enemy.Health); // Asegurar que la vida nunca sea negativa
                            Console.WriteLine($"║ ❤  Vida: {displayHealth}/{e.Enemy.MaxHealth} | ⚔ Ataque: {e.Enemy.Attack}".PadRight(51) + "║");
                            Console.WriteLine("╚════════════════════════════════════════════════╝\n");
                            Console.ResetColor();
                        });

                    Console.Write("\nElige un enemigo por número: ");
                    if (!TryParseInput(Console.ReadLine(), 1, enemiesOrdered.Count, out int enemyChoice))
                    {
                        Console.WriteLine("Selección inválida.");
                        Views.PrintKeyPressToContinue();
                        Console.Clear();
                        continue;
                    }

                    selectedEnemy = enemiesOrdered[enemyChoice - 1];
                }
                else
                {
                    // Solo hay un enemigo con vida > 0, seleccionarlo automáticamente
                    selectedEnemy = room.Enemies.FirstOrDefault(e => e.Health > 0);
                    if (selectedEnemy == null)
                        break; // No hay enemigos con vida, salir
                }

                // Bucle de combate: continuar hasta que el enemigo sea derrotado, el jugador huya o sea derrotado
                bool combatEnded = false;
                bool playerFled = false;

                while (!combatEnded && selectedEnemy.Health > 0 && gameState.Player.Health > 0)
                {
                    bool defending = false;

                    Console.Clear();

                    // ✅ Mostrar barras mejoradas con arte ASCII
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(AsciiArtService.GetEnemyArt(selectedEnemy));
                    Console.ResetColor();
                    Views.DrawHealthBar(selectedEnemy.Name, selectedEnemy.Health, selectedEnemy.MaxHealth);
                    Views.DrawHealthBar("Jugador", gameState.Player.Health, gameState.Player.MaxHealth);
                    Views.DrawManaBar(gameState.Player);

                    // ✅ Menú real que tienes en Views
                    Views.ShowMenuCombat(gameState.Player);

                    string? option = Console.ReadLine();

                    // Verificar si quiere ver el inventario (tecla 'I' o 'i')
                    if (option != null && (option.Trim().ToUpper() == "I"))
                    {
                        Views.ShowInventory(gameState.Player);
                        Views.PrintKeyPressToContinue();
                        Console.Clear();
                        continue;
                    }

                    // Tecla T: ir a la tienda de nivel 1 (comprar pociones y volver al combate)
                    if (option != null && (option.Trim().ToUpper() == "T"))
                    {
                        var shop1 = dungeon?.FirstOrDefault(r => r.IsShop && r.ShopLevel == 1);
                        if (shop1 != null)
                        {
                            ResolveShop(shop1, gameState);
                            JsonStorage.SaveGame(gameState);
                        }
                        Console.Clear();
                        continue;
                    }


                    // Como máximo 3 ataques especiales visibles/usables para no saturar consola
                    var specialAttacks = gameState.Player.LearnedAttacks
                        .Where(a => a.Id != 1 && gameState.Player.Level >= a.LevelRequired && gameState.Player.Mana >= a.ManaCost)
                        .OrderBy(a => a.Id)
                        .Take(3)
                        .ToList();
                    int maxOption = 1 + specialAttacks.Count + 3; // 1 básico + especiales + 3 acciones

                    // Mantengo tu validación (pero con TryParseInput para no inventar nada)
                    if (!TryParseInput(option, 1, maxOption, out int action))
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
                        Console.Clear();
                        continue; // Continuar el combate con el mismo enemigo
                    }

                    // Determinar qué acción se seleccionó
                    int otherActionsStart = 2 + specialAttacks.Count;

                    if (action == 1)
                    {
                        // Ataque básico (ahora consume maná)
                        var basicAttack = gameState.Player.LearnedAttacks.FirstOrDefault(a => a.Id == 1);
                        if (basicAttack == null)
                        {
                            basicAttack = CatalogService.GetAttacksCatalog().First(a => a.Id == 1);
                        }

                        if (gameState.Player.Mana < basicAttack.ManaCost)
                        {
                            Console.WriteLine($"No tienes suficiente maná para '{basicAttack.Name}' (necesitas {basicAttack.ManaCost}).");
                            Views.PrintKeyPressToContinue();
                            Console.Clear();
                            continue;
                        }

                        gameState.Player.Mana -= basicAttack.ManaCost;
                        int damage = CombatService.CalculateAttackDamage(gameState.Player, basicAttack, selectedEnemy);
                        Console.WriteLine($"Usas '{basicAttack.Name}' contra {selectedEnemy.Name} y le haces {damage} de daño.");
                        Console.WriteLine($"Maná restante: {gameState.Player.Mana}/{gameState.Player.MaxMana}");
                        Views.PrintKeyPressToContinue();
                        Console.Clear();

                        gameState.Stats.TotalDamage += damage;

                        if (CombatService.ApplyDamageToEnemy(selectedEnemy, damage))
                        {
                            HandleEnemyDefeated(selectedEnemy, gameState, itemCatalog, room);
                            combatEnded = true; // El combate terminó porque el enemigo fue derrotado
                            continue; // Salir del bucle de combate, volver al menú de selección de enemigos
                        }
                    }
                    else if (action >= 2 && action < otherActionsStart)
                    {
                        // Ataque especial aprendido
                        var selectedAttack = specialAttacks[action - 2];
                        
                        if (!CombatService.CanUseAttack(gameState.Player, selectedAttack))
                        {
                            Console.WriteLine($"No puedes usar {selectedAttack.Name}. Requisitos no cumplidos.");
                            Views.PrintKeyPressToContinue();
                            Console.Clear();
                            continue; // Continuar el combate con el mismo enemigo
                        }

                        int damage = CombatService.CalculateAttackDamage(gameState.Player, selectedAttack, selectedEnemy);
                        gameState.Player.Mana -= selectedAttack.ManaCost;

                        Console.WriteLine($"\n¡Usas '{selectedAttack.Name}'!");
                        Console.WriteLine($"{selectedAttack.Description}");
                        Console.WriteLine($"Haces {damage} de daño a {selectedEnemy.Name}.");
                        Console.WriteLine($"Mana restante: {gameState.Player.Mana}/{gameState.Player.MaxMana}");
                        Views.PrintKeyPressToContinue();
                        Console.Clear();

                        gameState.Stats.TotalDamage += damage;

                        if (CombatService.ApplyDamageToEnemy(selectedEnemy, damage))
                        {
                            HandleEnemyDefeated(selectedEnemy, gameState, itemCatalog, room);
                            combatEnded = true; // El combate terminó porque el enemigo fue derrotado
                            continue; // Salir del bucle de combate, volver al menú de selección de enemigos
                        }
                    }
                    else if (action == otherActionsStart)
                    {
                        // DEFENDER
                        Console.WriteLine("Te preparas para defenderte.");
                        Views.PrintKeyPressToContinue();
                        Console.Clear();
                        defending = true;
                    }
                    else if (action == otherActionsStart + 1)
                    {
                        // USAR POCIÓN (vida o maná)
                        var healthPotions = gameState.Player.Inventory.Where(i => i.Type == "Poción").ToList();
                        var manaPotions = gameState.Player.Inventory.Where(i => i.Type == "Poción de Mana").ToList();
                        var allPotions = healthPotions.Concat(manaPotions).ToList();
                        if (!allPotions.Any())
                        {
                            Console.WriteLine("No tienes pociones en tu inventario.");
                            Views.PrintKeyPressToContinue();
                            Console.Clear();
                            continue;
                        }

                        var potionGroups = allPotions
                            .GroupBy(p => new { p.Name, p.Type })
                            .Select(g => g.ToList())
                            .ToList();

                        Console.WriteLine("\n=== TUS POCIONES ===");
                        int num = 0;
                        foreach (var group in potionGroups)
                        {
                            var p = group.First();
                            int cnt = group.Count;
                            string efecto = p.Type == "Poción de Mana" ? $"Maná +{p.Value}" : $"Vida +{p.Value}";
                            Console.WriteLine($"{++num}. {p.Name} [{p.Rarity}] - {efecto} (x{cnt})");
                        }
                        Console.Write("\nElige una poción por número (0 para cancelar): ");
                        if (!TryParseInput(Console.ReadLine(), 0, potionGroups.Count, out int potionChoice))
                        {
                            Console.WriteLine("Selección inválida.");
                            Views.PrintKeyPressToContinue();
                            Console.Clear();
                            continue;
                        }
                        if (potionChoice == 0)
                        {
                            Console.WriteLine("Cancelado.");
                            Views.PrintKeyPressToContinue();
                            Console.Clear();
                            continue;
                        }

                        var selectedPotion = potionGroups[potionChoice - 1].First();
                        gameState.Player.Inventory.Remove(selectedPotion);

                        if (selectedPotion.Type == "Poción de Mana")
                        {
                            int oldMana = gameState.Player.Mana;
                            gameState.Player.Mana = Math.Min(gameState.Player.Mana + selectedPotion.Value, gameState.Player.MaxMana);
                            int actual = gameState.Player.Mana - oldMana;
                            Console.WriteLine($"\nHas usado {selectedPotion.Name}. Maná +{actual}.");
                            Views.DrawManaBar(gameState.Player);
                        }
                        else
                        {
                            int oldHealth = gameState.Player.Health;
                            int healAmount = selectedPotion.Value;
                            gameState.Player.Health = Math.Min(gameState.Player.Health + healAmount, gameState.Player.MaxHealth);
                            int actualHeal = gameState.Player.Health - oldHealth;
                            Console.WriteLine($"\nHas usado {selectedPotion.Name} y te has curado {actualHeal} puntos de vida.");
                            Views.DrawHealthBar("Jugador", gameState.Player.Health, gameState.Player.MaxHealth);
                        }
                        Views.PrintKeyPressToContinue();
                        Console.Clear();
                    }
                    else if (action == otherActionsStart + 2)
                    {
                        // HUIR
                        if (CombatService.TryEscape())
                        {
                            Console.WriteLine("Has conseguido huir del combate.");
                            Views.PrintKeyPressToContinue();
                            playerFled = true;
                            combatEnded = true; // El combate terminó porque el jugador huyó
                            break; // Salir del bucle de combate
                        }
                        else
                        {
                            Console.WriteLine("No has podido huir.");
                        }
                    }

                    // Regenerar mana cada turno (ataque básico y especiales ya consumieron mana arriba)
                    if (action >= 2 && action < otherActionsStart)
                    {
                        // Solo ataques especiales: mana ya restado
                    }
                    else if (action != 1)
                    {
                        // Defender, poción, huir: regenerar un poco de mana
                        gameState.Player.Mana = Math.Min(gameState.Player.Mana + 2, gameState.Player.MaxMana);
                    }

                    // =========================
                    // TURNO DEL ENEMIGO (si sigue vivo)
                    // =========================
                    if (selectedEnemy.Health > 0 && !combatEnded)
                    {
                        int enemyDamage = CombatService.CalculateEnemyDamage(selectedEnemy, gameState.Player, defending);
                        gameState.Player.Health -= enemyDamage;

                        Console.WriteLine($"{selectedEnemy.Name} te ataca y te hace {enemyDamage} de daño.");
                        Views.PrintKeyPressToContinue();
                        Console.Clear();

                        if (gameState.Player.Health <= 0)
                        {
                            Console.WriteLine("Has sido derrotado...");
                            Views.PrintKeyPressToContinue();
                            return true; // El jugador fue derrotado, terminar la sala
                        }
                    }
                }

                // Si el jugador huyó del combate, salir de la sala
                if (playerFled)
                {
                    return false; // El jugador huyó de la sala
                }
            }

            // Si sale del while es porque no hay enemigos o el jugador cayó
            return true;
        }

        /// <summary>
        /// Sala de recuperación: restaura vida y maná al máximo.
        /// </summary>
        public static void ResolveRecoveryRoom(GameState gameState)
        {
            gameState.Player.Health = gameState.Player.MaxHealth;
            gameState.Player.Mana = gameState.Player.MaxMana;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("╔════════════════════════════════════════════════╗");
            Console.WriteLine("║     🏥 SALA DE RECUPERACIÓN 🏥                ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝\n");
            Console.WriteLine("Descansas y recuperas por completo tu vida y tu maná.");
            Console.WriteLine($"Vida: {gameState.Player.Health}/{gameState.Player.MaxHealth}  |  Maná: {gameState.Player.Mana}/{gameState.Player.MaxMana}");
            Console.ResetColor();
            JsonStorage.SaveGame(gameState);
            Views.PrintKeyPressToContinue();
        }

        /// <summary>
        /// Resuelve una sala de tienda: comprar objetos o salir.
        /// Siempre devuelve true (al salir la sala queda completada).
        /// </summary>
        public static bool ResolveShop(Room room, GameState gameState)
        {
            var stock = room.ShopStock ?? new List<ShopEntry>();
            // En tramo final, forzar disponibilidad de Espada Legendaria aunque entres por tienda básica.
            int currentCombatLevel = gameState.Dungeon
                .ElementAtOrDefault(gameState.CurrentRoomIndex)?.CombatLevel ?? 0;
            bool inFinalStretch = currentCombatLevel >= 9;
            bool hasLegendaryInStock = stock.Any(s => s.Item.Name == "Espada Legendaria");
            if (inFinalStretch && !hasLegendaryInStock)
            {
                var legendarySword = CatalogService.GetItemsCatalog().FirstOrDefault(i => i.Name == "Espada Legendaria");
                if (legendarySword != null)
                {
                    stock.Insert(0, new ShopEntry { Item = legendarySword, Price = 250 });
                    room.ShopStock = stock;
                }
            }
            if (stock.Count == 0)
                return true;

            while (true)
            {
                Console.Clear();
                Views.ShowShop(room, gameState.Player);

                if (!TryParseInput(Console.ReadLine(), 0, stock.Count, out int choice))
                {
                    Console.WriteLine("Opción no válida.");
                    Views.PrintKeyPressToContinue();
                    Console.Clear();
                    continue;
                }

                if (choice == 0)
                {
                    Console.WriteLine("\nSales de la tienda.");
                    Views.PrintKeyPressToContinue();
                    return true;
                }

                var entry = stock[choice - 1];
                if (gameState.Player.Gold < entry.Price)
                {
                    Console.WriteLine("\nNo tienes suficiente oro.");
                    Views.PrintKeyPressToContinue();
                    Console.Clear();
                    continue;
                }

                gameState.Player.Gold -= entry.Price;
                var copy = new Item
                {
                    Id = entry.Item.Id,
                    Name = entry.Item.Name,
                    Type = entry.Item.Type,
                    Value = entry.Item.Value,
                    Rarity = entry.Item.Rarity
                };
                gameState.Player.Inventory = LootService.AddItemToInventory(gameState.Player.Inventory, copy);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n✓ Compraste {AsciiArtService.GetItemSymbol(copy)} {copy.Name} por {entry.Price} oro.");
                Console.ResetColor();
                JsonStorage.SaveGame(gameState);
                Views.PrintKeyPressToContinue();
                Console.Clear();
            }
        }

        private static void HandleEnemyDefeated(
            Enemy enemy,
            GameState gameState,
            List<Item> itemCatalog,
            Room room)
        {
            bool isLastRoom = gameState.CurrentRoomIndex == gameState.Dungeon.Count - 1;
            bool isLastEnemyInRoom = room.Enemies.Count == 1;
            bool isFinalBoss = isLastRoom && isLastEnemyInRoom && enemy.IsBoss;
            bool hasLegendarySword = gameState.Player.Inventory?.Any(i => i.Name == "Espada Legendaria") == true;

            // Final verdadero: solo si es el jefe final y llevas la Espada Legendaria
            if (isFinalBoss && hasLegendarySword)
            {
                Views.ShowFinalRevelation(enemy.Name);
                Views.ShowAncestralGodEnding();
                gameState.TrueEndingReached = true;
            }

            Console.WriteLine($"\n¡Has derrotado a {enemy.Name}!");

            int xpGained = enemy.IsBoss ? 40 : (10 + Math.Max(0, enemy.LevelMin) * 3);
            CombatService.GainExperience(gameState.Player, enemy);
            Console.WriteLine($"⭐ +{xpGained} experiencia. (Total: {gameState.Player.Experience})");

            // Revelación del Archi-Enemigo: solo en sala 10 (antes del jefe final) se revela la verdad
            if (enemy.Name.Contains("Archi-Enemigo", StringComparison.OrdinalIgnoreCase) && isLastRoom && !gameState.ArchiEnemyRevelationShown)
            {
                Views.ShowArchiEnemyRevelation(enemy.Name);
                gameState.ArchiEnemyRevelationShown = true;
            }

            int goldDrop = 5 + Math.Max(0, enemy.LevelMin) * 2;
            gameState.Player.Gold += goldDrop;
            Console.WriteLine($"💰 Obtienes {goldDrop} oro. (Total: {gameState.Player.Gold})");

            var playerInventory = gameState.Player.Inventory ??= new List<Item>();
            var autoPotions = LootService.AddAutoPotionDrops(enemy, itemCatalog, playerInventory);
            if (autoPotions.Any())
                Console.WriteLine($"⚗ Recoges automáticamente: {string.Join(", ", autoPotions)}");

            gameState.Stats.DefeatedEnemies.Add(enemy);

            // ✅ Loot garantizado: cada enemigo siempre suelta un item equipable
            var loot = LootService.GenerateLoot(enemy, itemCatalog, playerInventory);

                            // Preguntar si quiere recoger el item con estilo visual
                            string itemSymbol = AsciiArtService.GetItemSymbol(loot);
                            string raritySymbol = AsciiArtService.GetRaritySymbol(loot.Rarity);
                            
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                            Console.WriteLine($"║     💎 ¡LOOT OBTENIDO! 💎                    ║");
                            Console.WriteLine("╠════════════════════════════════════════════════╣");
                            Console.WriteLine($"║ {enemy.Name} ha soltado:                      ║");
                            Console.WriteLine($"║ {itemSymbol} {loot.Name} {raritySymbol} [{loot.Rarity}]".PadRight(51) + "║");
                            Console.WriteLine($"║ Tipo: {loot.Type} - Valor: {loot.Value}".PadRight(51) + "║");
                            
                            string description = loot.Type switch
                            {
                                "Arma" => "Este arma aumentará tu daño al equiparla.",
                                "Armadura" => "Esta armadura aumentará tu defensa al equiparla.",
                                "Poción" => $"Esta poción restaurará {loot.Value} puntos de vida al usarla.",
                                "Poción de Mana" => $"Restaura {loot.Value} puntos de maná al usarla.",
                                _ => "Un objeto misterioso..."
                            };
                            Console.WriteLine($"║ {description}".PadRight(51) + "║");
                            Console.WriteLine("╚════════════════════════════════════════════════╝");
                            Console.ResetColor();

                            Console.Write("\n¿Quieres recoger este item? (S/N): ");
            string? response = Console.ReadLine();
            
                            if (response != null && (response.Trim().ToUpper() == "S" || response.Trim().ToUpper() == "SI" || response.Trim().ToUpper() == "Y" || response.Trim().ToUpper() == "YES"))
                            {
                                gameState.Player.Inventory =
                                    LootService.AddItemToInventory(gameState.Player.Inventory, loot);

                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"\n✓ {AsciiArtService.GetItemSymbol(loot)} {loot.Name} añadido a tu inventario.");
                                Console.ResetColor();
                                
                                if (loot.Type == "Arma" || loot.Type == "Armadura")
                                {
                                    Console.ForegroundColor = ConsoleColor.Cyan;
                                    Console.WriteLine("✨ El item se equipará automáticamente.");
                                    Console.ResetColor();
                                }
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Yellow;
                                Console.WriteLine("\nHas decidido no recoger el item.");
                                Console.ResetColor();
                            }

            // Jefe final sin Espada Legendaria: no muere del todo; respawn para poder volver con la espada
            if (isFinalBoss && !hasLegendarySword)
            {
                Views.ShowNeedLegendarySwordMessage();
                room.Enemies.Remove(enemy);
                room.Enemies.Add(enemy.Clone());
            }
            else
            {
                room.Enemies.Remove(enemy);
                // Sala 5 y sala 10: el boss aparece solo cuando limpias todos los enemigos previos.
                if (!enemy.IsBoss)
                {
                    TrySpawnDelayedRoomBoss(room);
                }
            }

            // Guardar automáticamente después de derrotar un enemigo (puedes cargar la partida al volver a abrir el juego)
            JsonStorage.SaveGame(gameState);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n💾 Partida guardada automáticamente.");
            Console.ResetColor();

            Views.PrintKeyPressToContinue();
            Console.Clear();
        }

        private static void TrySpawnDelayedRoomBoss(Room room)
        {
            if (room.Enemies.Any())
                return;

            Enemy? delayedBoss = null;
            if (room.CombatLevel == 5)
            {
                delayedBoss = CatalogService.GetEnemiesCatalog()
                    .FirstOrDefault(e => e.IsBoss && e.LevelMin == 4);
            }
            else if (room.CombatLevel == 10)
            {
                delayedBoss = CatalogService.GetEnemiesCatalog()
                    .FirstOrDefault(e => e.IsBoss && e.LevelMin == 1);
            }

            if (delayedBoss == null)
                return;

            room.Enemies.Add(delayedBoss.Clone());
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n⚠ Un aura oscura aparece... ¡el jefe de la sala desciende al combate!");
            Console.ResetColor();
        }
    }
}
