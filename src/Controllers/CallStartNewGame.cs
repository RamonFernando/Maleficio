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

            var player = new Player();
            
            // Inicializar con el ataque básico
            var attacksCatalog = CatalogService.GetAttacksCatalog();
            var basicAttack = attacksCatalog.FirstOrDefault(a => a.Id == 1);
            if (basicAttack != null)
            {
                player.LearnedAttacks.Add(basicAttack);
            }

            var gameState = new GameState
            {
                Dungeon = dungeon,
                CurrentRoomIndex = 0,
                Player = player,
                Stats = new Stats()
            };

            Views.ShowIntroStory();
            PlayDungeon(gameState, itemCatalog, enemyCatalog);
        }
    }
}