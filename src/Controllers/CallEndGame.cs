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

            // Caso de derrota - salir sin completar el dungeon
            if (gameState.Player.Health <= 0)
            {
                Console.WriteLine("GAME OVER.");
                Console.WriteLine("Tu aventura termina aquí...");
                JsonStorage.DeleteSave();
                PrintKeyPressToContinue();
                return;
            }

            // Caso de victoria
            Console.WriteLine("Has completado Maleficio.\n");
            Console.WriteLine("Estadísticas finales:\n");

            Console.WriteLine($"Enemigos derrotados: {gameState.Stats.DefeatedEnemies.Count}");
            Console.WriteLine("¡La oscuridad ha sido derrotada!");

            JsonStorage.DeleteSave();
            PrintKeyPressToContinue();
        }
    }
}