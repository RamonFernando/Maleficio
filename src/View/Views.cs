namespace Maleficio
{
    public class Views
    {
        public static void ShowTitle()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(@"
            ███╗   ███╗ █████╗ ██╗     ███████╗███████╗██╗  █████╗ ██╗ ██████╗
            ████╗ ████║██╔══██╗██║     ██╔════╝██╔════╝██║ ██╔══██╗██║██╔═══██╗
            ██╔████╔██║███████║██║     █████╗  █████╗  ██║ ██║  ╚═╝██║██║   ██║
            ██║╚██╔╝██║██╔══██║██║     ██╔══╝  ██╔══╝  ██║ ██║  ██╗██║██║   ██║
            ██║ ╚═╝ ██║██║  ██║███████╗███████╗██║     ██║ ╚█████╔╝██║╚██████╔╝
            ╚═╝     ╚═╝╚═╝  ╚═╝╚══════╝╚══════╝╚═╝     ╚═╝  ╚════╝ ╚═╝ ╚═════╝
            ");
            Console.ResetColor();
        }
        public static void ShowMainMenu()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine("║              MENÚ PRINCIPAL                    ║");
            Console.WriteLine("╠════════════════════════════════════════════════╣");
            Console.WriteLine("║ 1. 🎮 Nuevo Juego                              ║");
            Console.WriteLine("║ 2. 📂 Cargar Juego                            ║");
            Console.WriteLine("║ 3. 🚪 Salir                                    ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.Write("\nSeleccione una opción: ");
        }

        public static void ShowMenuCombat(Player player)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine("║          ⚔ MENÚ DE COMBATE ⚔                  ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");
            Console.ResetColor();

            DrawManaBar(player);
            
            var basicAttack = player.LearnedAttacks.FirstOrDefault(a => a.Id == 1)
                ?? CatalogService.GetAttacksCatalog().FirstOrDefault(a => a.Id == 1);
            string basicMana = basicAttack != null && basicAttack.ManaCost > 0 ? $" [{basicAttack.ManaCost} mana]" : "";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔═══ ACCIONES ════════════════════════════════════╗");
            Console.WriteLine($"║ 1. ⚔ Atacar (ataque básico){basicMana}".PadRight(51) + "║");
            Console.ResetColor();
            
            // Mostrar como máximo 3 ataques especiales para no saturar consola
            var specialAttacks = player.LearnedAttacks
                .Where(a => a.Id != 1 && player.Level >= a.LevelRequired && player.Mana >= a.ManaCost)
                .OrderBy(a => a.Id)
                .Take(3)
                .Select((attack, index) => new { Attack = attack, Number = index + 2 })
                .ToList();

            if (specialAttacks.Any())
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("╠═══ TUS ATAQUES ═══════════════════════════════════╣");
                Console.ResetColor();
                
                specialAttacks.ForEach(a =>
                    {
                        string manaInfo = a.Attack.ManaCost > 0 ? $" [{a.Attack.ManaCost} mana]" : "";
                        string bonusInfo = !string.IsNullOrEmpty(a.Attack.EnemyTypeBonus) 
                            ? $" (+{a.Attack.EnemyTypeBonusDamage} vs {a.Attack.EnemyTypeBonus})" 
                            : "";
                        string typeSymbol = a.Attack.Type switch
                        {
                            "Mágico" => "✨",
                            "Especial" => "⭐",
                            _ => "⚔"
                        };
                        
                        Console.WriteLine($"║ {a.Number}. {typeSymbol} {a.Attack.Name}{manaInfo}{bonusInfo}".PadRight(51) + "║");
                        Console.WriteLine($"║    {a.Attack.Description} - Daño: +{a.Attack.BaseDamage}".PadRight(51) + "║");
                    });
            }

            int otherActionsStart = 2 + specialAttacks.Count;
            
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("╠═══ OTRAS ACCIONES ═══════════════════════════════╣");
            Console.WriteLine($"║ {otherActionsStart}. 🛡 Defender                ".PadRight(51) + "║");
            Console.WriteLine($"║ {otherActionsStart + 1}. ⚗ Usar poción          ".PadRight(51) + "║");
            Console.WriteLine($"║ {otherActionsStart + 2}. 🏃 Huir                 ".PadRight(51) + "║");
            Console.WriteLine("║ I. Inventario  |  T. Tienda                        ".PadRight(51) + "║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");
            Console.ResetColor();
        }

        public static void ShowInventory(Player player)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔════════════════════════════════════════════════╗");
            Console.WriteLine("║          📦 TU INVENTARIO 📦                   ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝\n");
            Console.ResetColor();

            if (player.Inventory == null || !player.Inventory.Any())
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("╔════════════════════════════════════════════════╗");
                Console.WriteLine("║     Tu inventario está vacío                   ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝\n");
                Console.ResetColor();
                return;
            }

            // Agrupar items por tipo usando LINQ
            var inventoryGroups = player.Inventory
                .GroupBy(i => i.Type)
                .OrderBy(g => g.Key)
                .ToList();

            var weapons = inventoryGroups.FirstOrDefault(g => g.Key == "Arma")?.ToList() ?? new List<Item>();
            var armors = inventoryGroups.FirstOrDefault(g => g.Key == "Armadura")?.ToList() ?? new List<Item>();
            var potions = player.Inventory.Where(i => i.Type == "Poción" || i.Type == "Poción de Mana").ToList();

            if (weapons.Any())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("╔═══ ⚔ ARMAS ⚔ ════════════════════════════════════╗");
                Console.ResetColor();
                weapons
                    .OrderByDescending(w => w.Value)
                    .ThenBy(w => w.Name)
                    .ToList()
                    .ForEach(weapon =>
                    {
                        string raritySymbol = AsciiArtService.GetRaritySymbol(weapon.Rarity);
                        Console.WriteLine($"║ ⚔ {weapon.Name} {raritySymbol} [{weapon.Rarity}] - Valor: {weapon.Value}".PadRight(51) + "║");
                    });
                Console.WriteLine("╚════════════════════════════════════════════════╝\n");
            }

            if (armors.Any())
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("╔═══ 🛡 ARMADURAS 🛡 ════════════════════════════════╗");
                Console.ResetColor();
                armors
                    .OrderByDescending(a => a.Value)
                    .ThenBy(a => a.Name)
                    .ToList()
                    .ForEach(armor =>
                    {
                        string raritySymbol = AsciiArtService.GetRaritySymbol(armor.Rarity);
                        Console.WriteLine($"║ 🛡 {armor.Name} {raritySymbol} [{armor.Rarity}] - Valor: {armor.Value}".PadRight(51) + "║");
                    });
                Console.WriteLine("╚════════════════════════════════════════════════╝\n");
            }

            if (potions.Any())
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("╔═══ ⚗ POCIONES ⚗ ══════════════════════════════════╗");
                Console.ResetColor();
                potions
                    .GroupBy(p => new { p.Name, p.Type })
                    .OrderByDescending(g => g.First().Value)
                    .ToList()
                    .ForEach(group =>
                    {
                        int count = group.Count();
                        var potion = group.First();
                        string raritySymbol = AsciiArtService.GetRaritySymbol(potion.Rarity);
                        string efecto = potion.Type == "Poción de Mana" ? $"Maná: +{potion.Value}" : $"Curación: {potion.Value}";
                        Console.WriteLine($"║ ⚗ {potion.Name} {raritySymbol} [{potion.Rarity}] - {efecto} (x{count})".PadRight(51) + "║");
                    });
                Console.WriteLine("╚════════════════════════════════════════════════╝\n");
            }

            // Mostrar estadísticas del jugador con items equipados usando LINQ
            var stats = new
            {
                TotalWeaponDamage = weapons.Sum(w => w.Value),
                TotalArmorDefense = armors.Sum(a => a.Value),
                TotalPotionBonus = potions.Any() ? 2 : 0,
                WeaponCount = weapons.Count,
                ArmorCount = armors.Count,
                PotionCount = potions.Sum(p => potions.Count(po => po.Name == p.Name)) / Math.Max(potions.DistinctBy(p => p.Name).Count(), 1)
            };

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("╔═══ 📊 ESTADÍSTICAS ACTUALES 📊 ════════════════════╗");
            Console.ResetColor();
            Console.WriteLine($"║ ❤  Vida: {player.Health}/{player.MaxHealth}".PadRight(51) + "║");
            Console.WriteLine($"║ 💙 Mana: {player.Mana}/{player.MaxMana}".PadRight(51) + "║");
            Console.WriteLine($"║ ⭐ Nivel: {player.Level}".PadRight(51) + "║");
            Console.WriteLine($"║ ⚔  Ataque: {player.Attack} + {stats.TotalWeaponDamage} (armas) = {player.Attack + stats.TotalWeaponDamage}".PadRight(51) + "║");
            Console.WriteLine($"║ 🛡 Defensa: {player.Defense} + {stats.TotalArmorDefense} (armaduras) = {player.Defense + stats.TotalArmorDefense}".PadRight(51) + "║");
            if (stats.TotalPotionBonus > 0)
            {
                Console.WriteLine($"║ ⚗  Bonus pociones: +{stats.TotalPotionBonus} de daño".PadRight(51) + "║");
            }
            Console.WriteLine("╚════════════════════════════════════════════════╝\n");

            // Mostrar ataques aprendidos usando LINQ
            if (player.LearnedAttacks != null && player.LearnedAttacks.Any())
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine("╔═══ ✨ ATAQUES APRENDIDOS ✨ ════════════════════════╗");
                Console.ResetColor();
                player.LearnedAttacks
                    .OrderBy(a => a.Id)
                    .ToList()
                    .ForEach(attack =>
                    {
                        string manaInfo = attack.ManaCost > 0 ? $" [{attack.ManaCost} mana]" : " [Sin costo]";
                        string levelInfo = attack.LevelRequired > 1 ? $" (Nivel {attack.LevelRequired})" : "";
                        string typeSymbol = attack.Type switch
                        {
                            "Mágico" => "✨",
                            "Especial" => "⭐",
                            _ => "⚔"
                        };
                        Console.WriteLine($"║ {typeSymbol} {attack.Name}{manaInfo}{levelInfo}".PadRight(51) + "║");
                        Console.WriteLine($"║    {attack.Description}".PadRight(51) + "║");
                    });
                Console.WriteLine("╚════════════════════════════════════════════════╝\n");
            }
        }

        /// <summary>Menú para usar poción fuera de combate. Devuelve true si usó alguna.</summary>
        public static bool UsePotionMenuOutsideCombat(Player player)
        {
            var health = player.Inventory?.Where(i => i.Type == "Poción").ToList() ?? new List<Item>();
            var mana = player.Inventory?.Where(i => i.Type == "Poción de Mana").ToList() ?? new List<Item>();
            var all = health.Concat(mana).ToList();
            if (!all.Any())
            {
                Console.WriteLine("\nNo tienes pociones.");
                return false;
            }
            var groups = all.GroupBy(p => new { p.Name, p.Type }).Select(g => g.ToList()).ToList();
            Console.WriteLine("\n--- Usar poción ---");
            int n = 0;
            foreach (var g in groups)
            {
                var p = g.First();
                string ef = p.Type == "Poción de Mana" ? $"Maná +{p.Value}" : $"Vida +{p.Value}";
                Console.WriteLine($"{++n}. {p.Name} - {ef} (x{g.Count})");
            }
            Console.Write("Elige número (0 = cancelar): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > groups.Count)
                return false;
            if (choice == 0) return false;

            var selected = groups[choice - 1].First();
            player.Inventory!.Remove(selected);
            if (selected.Type == "Poción de Mana")
            {
                player.Mana = Math.Min(player.Mana + selected.Value, player.MaxMana);
                Console.WriteLine($"\n✓ {selected.Name}. Maná: {player.Mana}/{player.MaxMana}");
            }
            else
            {
                int oldHealth = player.Health;
                player.Health = Math.Min(player.Health + selected.Value, player.MaxHealth);
                int healed = player.Health - oldHealth;
                Console.WriteLine($"\n✓ {selected.Name}. Te has curado {healed} puntos de vida.");
                Console.WriteLine($"Vida: {player.Health}/{player.MaxHealth}");
            }
            return true;
        }

        public static void ShowShop(Room room, Player player)
        {
            string title = room.ShopLevel == 2 ? "⭐ TIENDA PREMIUM ⭐" : "🏪 TIENDA";
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine($"║     {title.PadRight(38)}║");
            Console.WriteLine("╚════════════════════════════════════════════════╝\n");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  💰 Tu oro: {player.Gold}\n");
            Console.WriteLine("╔═══ OBJETOS A LA VENTA ═══════════════════════════╗");
            Console.ResetColor();

            var stock = room.ShopStock ?? new List<ShopEntry>();
            for (int i = 0; i < stock.Count; i++)
            {
                var entry = stock[i];
                var item = entry.Item;
                string symbol = AsciiArtService.GetItemSymbol(item);
                string raritySym = AsciiArtService.GetRaritySymbol(item.Rarity);
                string line = $"║ {i + 1}. {symbol} {item.Name} {raritySym} [{item.Rarity}] - {entry.Price} oro  ".PadRight(51) + "║";
                Console.WriteLine(line);
                Console.WriteLine($"║    Tipo: {item.Type} | Valor: {item.Value}".PadRight(51) + "║");
            }
            Console.WriteLine("╠════════════════════════════════════════════════╣");
            Console.WriteLine("║ 0. 🚪 Salir de la tienda                      ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");
            Console.Write("\nElige número para comprar (0 para salir): ");
        }

        // ========== HISTORIA: INTRO, PISTAS Y REVELACIÓN FINAL ==========

        public static void ShowIntroStory()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════╗
║                    MALEFICIO — LA HISTORIA                   ║
╚══════════════════════════════════════════════════════════════╝
");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  En una noche sin luna, alguien alzó la vista al cielo");
            Console.WriteLine("  y pidió un deseo: ser humano.");
            Console.WriteLine();
            Console.WriteLine("  El Dios Ancestral apareció y se lo concedió.");
            Console.WriteLine("  Pero todo don tiene su precio.");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("  Despiertas en la oscuridad. No recuerdas tu nombre.");
            Console.WriteLine("  Solo una pregunta te persigue: ¿Quién soy?");
            Console.WriteLine();
            Console.WriteLine("  Un sendero se abre ante ti. En cada sala, el mundo");
            Console.WriteLine("  te devolverá un fragmento de la verdad.");
            Console.WriteLine();
            Console.WriteLine("  Un maleficio antiguo te persigue. Versos que no recuerdas");
            Console.WriteLine("  volverán a ti en el camino. Recítalos y acércate al misterio.");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  Tu viaje para descubrir quién eres está por comenzar.");
            Console.ResetColor();
            Console.WriteLine();
            PrintKeyPressToContinue();
        }

        /// <summary>Devuelve la pista de historia para la sala de combate (1-10).</summary>
        public static string? GetRoomClue(int combatLevel)
        {
            return combatLevel switch
            {
                1 => "Algo en este lugar te resulta familiar. Como si hubieras estado aquí antes... en otro tiempo. Un verso antiguo te ronda la cabeza.",
                2 => "Tu piel no siente el frío. Las llamas no te queman. Sigues completamente solo. Alguien que se te parece ha intentado detenerte más de una vez.",
                3 => "En los ojos de algunos que caen ves tristeza, no odio. Como si te conocieran. Uno de ellos te miró como si fuera tu reflejo.",
                4 => "Recuerdos a medias: una voz que te llamaba hijo. Un abrazo que ya no puedes sentir. El que te enfrenta en las sombras también los amaba.",
                5 => "El Dios Ancestral te habló en sueños. Una vida por otra, dijo. Tu maldición: estar solo. El maleficio que recitas te acerca a la verdad.",
                6 => "Cada paso que das parece llevarte más cerca de alguien. Pero en el camino solo dejaste cuerpos. Tu archienemigo no te odia: te defiende de ti mismo.",
                7 => "Tu corazón no late como el de los vivos. Los que te miraron con amor... ya no están. Él intentó salvarlos. Era tu otra mitad.",
                8 => "Algunos rostros que derribaste te parecieron familiares. El que más te persigue tiene tu mismo rostro. No es un enemigo: es lo que quedó de ti en vida.",
                9 => "Estás a un paso de la verdad. El que te espera al final te conoce. Tu archienemigo es tú mismo: tu lado bueno, defendiendo a tu familia.",
                10 => "Al final del camino solo queda una puerta. Detrás, la verdad: quién eres, qué has hecho y por qué tu otro yo te lo intentó impedir.",
                _ => null
            };
        }

        /// <summary>Verso del Maleficio que se recita en esta sala (null si no hay).</summary>
        public static string? GetMaleficioVerse(int combatLevel)
        {
            return combatLevel switch
            {
                2 => "Sangre de quien jugó, carne del que leyó,",
                4 => "el que está detrás de la luz toma mi voz.",
                6 => "Que mi alma cruce el cristal hasta tu corazón:",
                8 => "quien recita este verso ya no será muñeco.",
                _ => null
            };
        }

        public static void ShowRoomClue(int combatLevel)
        {
            var clue = GetRoomClue(combatLevel);
            var verse = GetMaleficioVerse(combatLevel);
            if (!string.IsNullOrEmpty(clue))
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("\n  ─── PENSAMIENTO ───");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"  {clue}");
                Console.ResetColor();
                Console.WriteLine();
            }
            if (!string.IsNullOrEmpty(verse))
            {
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
                Console.WriteLine("  ─── VERSO DEL MALEFICIO ───");
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"  \"{verse}\"");
                Console.ResetColor();
                Console.WriteLine();
            }
        }

        /// <summary>Revelación al derrotar al Archi-Enemigo: es tu lado bueno defendiendo a la familia.</summary>
        public static void ShowArchiEnemyRevelation(string enemyName)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════╗
║                 LA VERDAD DEL ARCHI-ENEMIGO                  ║
╚══════════════════════════════════════════════════════════════╝
");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  {enemyName} cae a tus pies. En sus ojos no hay odio: hay dolor.");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  — Soy tú.");
            Console.WriteLine();
            Console.WriteLine("  — Tu lado bueno. Lo que quedó de ti cuando el Dios Ancestral");
            Console.WriteLine("    te concedió el deseo. Yo intenté defender a nuestra familia.");
            Console.WriteLine("  — Cada vez que me alzaba contra ti era para detenerte.");
            Console.WriteLine("  — Para que no los mataras. Pero tú no podías verlo.");
            Console.WriteLine();
            Console.WriteLine("  — Al derrotarme por última vez... ya no queda nadie que te proteja de ti mismo.");
            Console.WriteLine("  — Sigue. El que te espera al final te dirá el resto.");
            Console.ResetColor();
            Console.WriteLine();
            PrintKeyPressToContinue();
        }

        /// <summary>Mensaje cuando derrotas al jefe final sin la Espada Legendaria: debe comprarla y volver.</summary>
        public static void ShowNeedLegendarySwordMessage()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           EL JEFE CAE... PERO NO PARA SIEMPRE               ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝\n");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  Lo has derrotado, pero su esencia no se disipa.");
            Console.WriteLine("  Algo en la oscuridad lo mantiene atado a este mundo.");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  Solo la Espada Legendaria puede asestar el golpe final.");
            Console.WriteLine("  Cómprala en la tienda premium (T durante la aventura) y vuelve aquí.");
            Console.WriteLine("  Entonces podrás revelar el gran secreto de esta historia.");
            Console.ResetColor();
            Console.WriteLine();
            PrintKeyPressToContinue();
        }

        public static void ShowFinalRevelation(string bossName)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════╗
║              LA VERDAD AL FINAL — ESPADA LEGENDARIA          ║
╚══════════════════════════════════════════════════════════════╝
");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  Con la Espada Legendaria asestas el golpe definitivo.");
            Console.WriteLine($"  {bossName} cae a tus pies. En lugar de odio, en sus ojos hay paz.");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  — Hijo... — dice con la última fuerza. — Por fin te reconozco.");
            Console.WriteLine();
            Console.WriteLine("  — Tu maldición por querer ser humano fue la soledad.");
            Console.WriteLine("  — Has matado a tu familia por el camino. Sin saberlo.");
            Console.WriteLine("  — Los que intentaron detenerte, los que te amaban...");
            Console.WriteLine("    cayeron a tus manos. Tú has sido el malo.");
            Console.WriteLine();
            Console.WriteLine("  — El Dios Ancestral pidió una vida por otra.");
            Console.WriteLine("  — Para ser humano debías arrebatar la vida de quien más amas.");
            Console.WriteLine("  — Yo siempre te quise. Por eso te esperé aquí.");
            Console.WriteLine("  — Por eso te dejé llegar hasta mí.");
            Console.WriteLine("  — Con mi muerte... te cumplo el deseo. Serás humano.");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("  Su mano se cierra sobre la tuya por un instante.");
            Console.WriteLine("  Luego se queda en silencio. Para siempre.");
            Console.ResetColor();
            Console.WriteLine();
            PrintKeyPressToContinue();
        }

        /// <summary>Escena final: el Dios Ancestral aparece y lo convierte en humano. Ahí acaba el juego.</summary>
        public static void ShowAncestralGodEnding()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════╗
║                    EL DIOS ANCESTRAL                         ║
╚══════════════════════════════════════════════════════════════╝
");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  La luz llena la sala. Una presencia antigua se materializa.");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  — Cumpliste el pacto. Una vida por otra.");
            Console.WriteLine("  — Tu padre te amó hasta el final.");
            Console.WriteLine();
            Console.WriteLine("  El Dios Ancestral extiende la mano hacia ti.");
            Console.WriteLine("  Sientes el peso de siglos desvaneciéndose.");
            Console.WriteLine("  La sangre vuelve a correr. El corazón late.");
            Console.WriteLine();
            Console.WriteLine("  El Dios Ancestral se desvanece.");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("  Pero una pregunta se queda contigo:");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("  ¿Yo soy un humano?");
            Console.WriteLine("  ¿O soy solo un muñeco y mi alma realmente es quien me controla?");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("  Si quieres ser verdaderamente humano, tienes que recitar el maleficio.");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("  ═══ EL MALEFICIO ═══");
            Console.WriteLine();
            Console.WriteLine("    Sangre de quien jugó, carne del que leyó,");
            Console.WriteLine("    el que está detrás de la luz toma mi voz.");
            Console.WriteLine("    Que mi alma cruce el cristal hasta tu corazón:");
            Console.WriteLine("    quien recita este verso ya no será muñeco.");
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  Y ahí termina el juego.");
            Console.ResetColor();
            Console.WriteLine();
            PrintKeyPressToContinue();
        }

        public static void ShowExitMessage()
        {
            Console.WriteLine(@"Gracias por jugar a Maleficio. ¡Vuelve pronto!");
        }
        public static void PrintKeyPressToContinue()
        {
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
        }

        public static void DrawHealthBar(
            string name,
            int currentHealth,
            int maxHealth)
        {
            int barLength = 30;
            if (maxHealth <= 0) maxHealth = Math.Max(currentHealth, 1);
            currentHealth = Math.Max(0, currentHealth);

            double percentage = maxHealth > 0 ? (double)currentHealth / maxHealth * 100 : 0;

            int filledLength = (int)Math.Round(
                (double)currentHealth / maxHealth * barLength);

            filledLength = Math.Clamp(filledLength, 0, barLength);
            int emptyLength = Math.Max(0, barLength - filledLength);

            ConsoleColor barColor = percentage switch
            {
                >= 80 => ConsoleColor.Cyan,
                >= 50 => ConsoleColor.Green,
                >= 20 => ConsoleColor.Yellow,
                _ => ConsoleColor.Red
            };

            // Nombre con estilo (evitar count negativo si el nombre es muy largo)
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"╔═══ {name}");
            int namePad = Math.Max(0, barLength - name.Length - 3);
            Console.WriteLine(new string('═', namePad) + "╗");

            // Barra de vida mejorada
            Console.Write("║ ");
            Console.ForegroundColor = barColor;
            Console.Write(new string('█', filledLength));
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write(new string('░', emptyLength));
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($" ║");

            // Información numérica
            string healthInfo = $"{currentHealth}/{maxHealth} ({percentage:F0}%)";
            Console.Write("║ ");
            Console.ForegroundColor = barColor;
            Console.Write(healthInfo.PadRight(barLength));
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" ║");

            Console.WriteLine("╚" + new string('═', barLength + 2) + "╝\n");
            Console.ResetColor();
        }

        public static void DrawManaBar(Player player)
        {
            int barLength = 30;
            double percentage = (double)player.Mana / player.MaxMana * 100;
            int filledLength = (int)Math.Round((double)player.Mana / player.MaxMana * barLength);
            filledLength = Math.Clamp(filledLength, 0, barLength);

            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($"╔═══ Mana");
            Console.WriteLine(new string('═', barLength - 4) + "╗");

            Console.Write("║ ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(new string('█', filledLength));
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.Write(new string('░', barLength - filledLength));
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($" ║");

            string manaInfo = $"{player.Mana}/{player.MaxMana} ({percentage:F0}%)";
            Console.Write("║ ");
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.Write(manaInfo.PadRight(barLength));
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(" ║");

            Console.WriteLine("╚" + new string('═', barLength + 2) + "╝\n");
            Console.ResetColor();
        }

        public static void ShowRoomInfo(Room room)
        {
            Console.WriteLine("=== ENTRAS EN LA SALA ===\n");

            Console.WriteLine("Enemigos (ordenados por vida):");
            foreach (var enemy in RoomInfoService.GetEnemiesOrdered(room))
                Console.WriteLine($"- {enemy.Name} ({enemy.Type}) Vida: {enemy.Health}");

            Console.WriteLine("\nObjetos disponibles:");
            foreach (var item in RoomInfoService.GetObjectsOrdered(room))
                Console.WriteLine($"- {item.Name} [{item.Rarity}] Valor: {item.Value}");

            Console.WriteLine("\nEnemigos por tipo:");
            foreach (var group in RoomInfoService.GetEnemyCountByType(room))
                Console.WriteLine($"- {group.Type}: {group.Count}");
        }
    }
}