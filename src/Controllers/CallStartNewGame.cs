namespace Maleficio
{
    public static class CallStartNewGame
    {
        // =========================
        // NUEVO JUEGO
        // =========================
        public static void StartNewGame()
        {
            Console.Clear();
            JsonStorage.DeleteSave();
            Console.WriteLine("Comienzas una nueva aventura en Maleficio...\n");

            var enemyCatalog = GetEnemiesCatalog();
            var itemCatalog = GetItemsCatalog();

            var dungeon = GenerateDungeon(enemyCatalog, itemCatalog);

            var gameState = new GameState
            {
                Dungeon = dungeon,
                CurrentRoomIndex = 0,
                Player = new Player(),
                Stats = new Stats()
            };

            PlayDungeon(gameState, itemCatalog);
        }
    }
}