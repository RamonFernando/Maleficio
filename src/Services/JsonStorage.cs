
namespace Maleficio
{
    public static class JsonStorage
    {
        // Ruta de guardado: junto al ejecutable para que cargar partida funcione al reabrir el juego
        private static readonly string JsonFolder = Path.Combine(AppContext.BaseDirectory, "save");
        private static readonly string DungeonPath = Path.Combine(JsonFolder, "dungeon.json");
        private static readonly string SavePath = Path.Combine(JsonFolder, "save.json");

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true
        };

        private static readonly JsonSerializerOptions LoadOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        // 1 Asegura que la carpeta de guardado existe
        public static void EnsureJsonFolder()
        {
            if (!Directory.Exists(JsonFolder))
            {
                Directory.CreateDirectory(JsonFolder);
            }
        }

        // 2 Guarda el dungeon generado
        public static void SaveDungeon(List<Room> dungeon)
        {
            EnsureJsonFolder();

            string json = JsonSerializer.Serialize(dungeon, JsonOptions);
            File.WriteAllText(DungeonPath, json);
        }

        // 3 Carga el dungeon (si existe)
        public static List<Room>? LoadDungeon()
        {
            if (!File.Exists(DungeonPath))
                return null;

            string json = File.ReadAllText(DungeonPath);
            return JsonSerializer.Deserialize<List<Room>>(json);
        }

        // 4 Guarda el estado completo del juego
        public static void SaveGame(GameState state)
        {
            EnsureJsonFolder();

            // Limpiar enemigos muertos de todas las salas antes de guardar
            foreach (var room in state.Dungeon)
            {
                if (room.Enemies != null)
                {
                    room.Enemies.RemoveAll(e => e.Health <= 0);
                }
            }

            string json = JsonSerializer.Serialize(state, JsonOptions);
            File.WriteAllText(SavePath, json);
        }

        // 5 Carga la partida guardada (desde donde la dejaste)
        public static GameState? LoadSaveGame()
        {
            if (!File.Exists(SavePath))
                return null;

            string json = File.ReadAllText(SavePath);
            return JsonSerializer.Deserialize<GameState>(json, LoadOptions);
        }

        // 6 Borra la partida guardada (opcional)
        public static void DeleteSave()
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
        }
    }
}
