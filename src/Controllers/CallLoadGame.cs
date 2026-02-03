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
                return;
            }

            Console.WriteLine("Partida cargada correctamente.\n");

            var itemCatalog = CatalogService.GetItemsCatalog();

            PlayDungeon(gameState, itemCatalog);
        }
    }
}