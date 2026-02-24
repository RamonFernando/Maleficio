namespace Maleficio
{
    public static class CallLoadGame
    {
        // =========================
        // CARGAR JUEGO
        // =========================
        public static void LoadGame()
        {
            Console.Clear();

            var gameState = JsonStorage.LoadSaveGame();

            if (gameState == null)
            {
                Console.WriteLine("No hay ninguna partida guardada.");
                Views.PrintKeyPressToContinue();
                Console.Clear();
                return;
            }

            var itemCatalog = CatalogService.GetItemsCatalog();
            var enemyCatalog = CatalogService.GetEnemiesCatalog();

            // Sanea partidas antiguas para no arrastrar enemigos dañados entre salas.
            NormalizeLoadedDungeon(gameState, enemyCatalog);
            JsonStorage.SaveGame(gameState);

            Console.WriteLine("Partida cargada correctamente.");
            Console.WriteLine($"  Sala actual: {gameState.CurrentRoomIndex + 1} | Vida: {gameState.Player.Health}/{gameState.Player.MaxHealth} | Oro: {gameState.Player.Gold}\n");

            PlayDungeon(gameState, itemCatalog, enemyCatalog);
        }

        private static void NormalizeLoadedDungeon(GameState gameState, List<Enemy> enemyCatalog)
        {
            if (gameState.Dungeon == null || !gameState.Dungeon.Any())
                return;

            for (int i = 0; i < gameState.Dungeon.Count; i++)
            {
                var room = gameState.Dungeon[i];
                if (room.IsShop)
                    continue;

                room.Enemies ??= new List<Enemy>();

                // Salas futuras: regenerar con enemigos nuevos y vida completa.
                if (i > gameState.CurrentRoomIndex)
                {
                    room.Enemies = DungeonGenerator.GetClonedEnemiesForLevel(room.CombatLevel, enemyCatalog);
                    continue;
                }

                // Sala actual: conservar progreso, pero limpiar datos inválidos.
                if (i == gameState.CurrentRoomIndex)
                {
                    room.Enemies = room.Enemies
                        .Where(e => e.Health > 0)
                        .Select(e =>
                        {
                            var clone = e.Clone();
                            clone.Health = Math.Clamp(e.Health, 1, clone.MaxHealth);
                            return clone;
                        })
                        .ToList();

                    if (!room.Enemies.Any())
                    {
                        room.Enemies = DungeonGenerator.GetClonedEnemiesForLevel(room.CombatLevel, enemyCatalog);
                    }

                    continue;
                }

                // Salas pasadas: solo quitar cadáveres.
                room.Enemies.RemoveAll(e => e.Health <= 0);
            }
        }
    }
}