namespace Maleficio
{
    public static class CallEndGame
    {
        // =========================
        // FINAL DEL JUEGO
        // =========================
        public static void EndGame(GameState gameState)
        {
            Console.Clear();

            // Final verdadero: ya se mostró la revelación y el Dios Ancestral. Solo créditos mínimos.
            if (gameState.TrueEndingReached)
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("\n  FIN — Maleficio\n");
                Console.ResetColor();
                Console.WriteLine("  Gracias por jugar.");
                JsonStorage.DeleteSave();
                PrintKeyPressToContinue();
                return;
            }

            // Caso de derrota - salir sin completar el dungeon
            if (gameState.Player.Health <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(@"
╔════════════════════════════════════════════════╗
║                                              ║
║            ╔═══════════════╗                 ║
║            ║  GAME OVER    ║                 ║
║            ╚═══════════════╝                 ║
║                                              ║
║        Tu aventura termina aquí...           ║
║                                              ║
╚════════════════════════════════════════════════╝");
                Console.ResetColor();
                JsonStorage.DeleteSave();
                PrintKeyPressToContinue();
                return;
            }

            // Caso de victoria - mostrar estadísticas usando LINQ
            var stats = new
            {
                DefeatedEnemies = gameState.Stats.DefeatedEnemies.Count,
                TotalDamage = gameState.Stats.TotalDamage,
                EnemiesByType = gameState.Stats.DefeatedEnemies
                    .GroupBy(e => e.Type)
                    .Select(g => new { Type = g.Key, Count = g.Count() })
                    .OrderByDescending(x => x.Count)
                    .ToList(),
                BossesDefeated = gameState.Stats.DefeatedEnemies.Count(e => e.IsBoss),
                ItemsCollected = gameState.Player.Inventory.Count,
                FinalLevel = gameState.Player.Level
            };

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(@"
╔════════════════════════════════════════════════╗
║                                              ║
║        ╔═══════════════════════╗             ║
║        ║   ¡VICTORIA!          ║             ║
║        ╚═══════════════════════╝             ║
║                                              ║
║     Has completado Maleficio                 ║
║                                              ║
╚════════════════════════════════════════════════╝");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n╔═══ 📊 ESTADÍSTICAS FINALES 📊 ════════════════════════╗");
            Console.WriteLine($"║ ⭐ Nivel Final: {stats.FinalLevel}".PadRight(51) + "║");
            Console.WriteLine($"║ ⚔  Enemigos Derrotados: {stats.DefeatedEnemies}".PadRight(51) + "║");
            Console.WriteLine($"║ 💥 Daño Total Causado: {stats.TotalDamage}".PadRight(51) + "║");
            Console.WriteLine($"║ 👑 Bosses Derrotados: {stats.BossesDefeated}".PadRight(51) + "║");
            Console.WriteLine($"║ 📦 Items Recolectados: {stats.ItemsCollected}".PadRight(51) + "║");
            
            if (stats.EnemiesByType.Any())
            {
                Console.WriteLine("╠═══ Enemigos por Tipo ═══════════════════════════════╣");
                stats.EnemiesByType.ForEach(e =>
                {
                    Console.WriteLine($"║   • {e.Type}: {e.Count}".PadRight(51) + "║");
                });
            }
            
            Console.WriteLine("╚════════════════════════════════════════════════╝");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n✨ ¡La oscuridad ha sido derrotada! ✨\n");
            Console.ResetColor();

            JsonStorage.DeleteSave();
            PrintKeyPressToContinue();
        }
    }
}