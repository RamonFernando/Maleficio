namespace Maleficio
{
    public static class CallPlayDungeon
    {
        // =========================
        // LOOP PRINCIPAL DEL DUNGEON
        // =========================
        public static void PlayDungeon(GameState gameState, List<Item> itemCatalog)
        {
            Console.WriteLine($"DEBUG: Sala actual = {gameState.CurrentRoomIndex}");
            PrintKeyPressToContinue();
            
            while (gameState.CurrentRoomIndex < gameState.Dungeon.Count &&
                gameState.Player.Health > 0)
            {
                var currentRoom = gameState.Dungeon[gameState.CurrentRoomIndex];

                Console.Clear();
                Console.WriteLine($"Has entrado en la sala {currentRoom.Id}.\n");

                ResolveRoom(currentRoom, gameState, itemCatalog);

                gameState.CurrentRoomIndex++;
                Console.WriteLine($"DEBUG: Sala actual = {gameState.CurrentRoomIndex}");
                Console.WriteLine($"DEBUG: Lista de enemigos restantes = {string.Join(", ", currentRoom.Enemies.Select(e => e.Name))}");
                PrintKeyPressToContinue();
                SaveGame(gameState);

                Console.WriteLine("\nAvanzas a la siguiente sala...");
                PrintKeyPressToContinue();
            }

            EndGame(gameState);
        }
    }
}