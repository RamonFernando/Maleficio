namespace Maleficio.Services
{
    public static class AsciiArtService
    {
        /// <summary>
        /// Obtiene el arte ASCII para un enemigo según su tipo
        /// </summary>
        public static string GetEnemyArt(Enemy enemy)
        {
            return enemy.Type switch
            {
                "Orco" => GetOrcArt(),
                "No-Muerto" => GetUndeadArt(),
                "Bestia" => GetBeastArt(),
                "Boss" => GetBossArt(enemy),
                _ => GetDefaultEnemyArt()
            };
        }

        private static string GetOrcArt()
        {
            return @"
        .---.
       /     \
      | () () |
       \  ^  /
        |||||
   ____/     \____
  /   __     __   \
 /   /  \   /  \   \
|   |    | |    |   |
|   |    | |    |   |
|   |    | |    |   |
/   /    / \\    \\   \\
|___|    /   \\    |___|
       |     |
       |     |
       |     |
      /       \\
     /         \\
";
        }

        private static string GetUndeadArt()
        {
            return @"
        .---.
       /     \\
      | X X |
       \\  ~  /
        |||||
   ____/     \\____
  /   __     __   \\
 /   /  \\   /  \\   \\
|   |    | |    |   |
|   |    | |    |   |
|   |    | |    |   |
/   /    / \\    \\   \\
|___|    /   \\    |___|
       |     |
       |     |
       |     |
      /       \\
     /         \\
";
        }

        private static string GetBeastArt()
        {
            return @"
        .---.
       /     \\
      | ^ ^ |
       \\  v  /
        |||||
   ____/     \\____
  /   __     __   \\
 /   /  \\   /  \\   \\
|   |    | |    |   |
|   |    | |    |   |
|   |    | |    |   |
/   /    / \\    \\   \\
|___|    /   \\    |___|
       |     |
       |     |
       |     |
      /       \\
     /         \\
";
        }

        private static string GetBossArt(Enemy enemy)
        {
            if (enemy.Name.Contains("Ancestral"))
            {
                return @"
      .-------.
     /         \\
    |  ()   ()  |
     \\    ^    /
      |||||||||
  ____/       \\____
 /   ___     ___   \\
/   /   \\   /   \\   \\
|   |     | |     |   |
|   |     | |     |   |
|   |     | |     |   |
|   |     | |     |   |
/   /     / \\     \\   \\
|___|     /   \\     |___|
        |       |
        |       |
        |       |
       /         \\
      /           \\
  _  /             \\  _
 ( )/               \\( )
  V                 V
";
            }
            return @"
      .-------.
     /         \\
    |  ()   ()  |
     \\    ^    /
      |||||||||
  ____/       \\____
 /   ___     ___   \\
/   /   \\   /   \\   \\
|   |     | |     |   |
|   |     | |     |   |
|   |     | |     |   |
/   /     / \\     \\   \\
|___|     /   \\     |___|
        |       |
        |       |
        |       |
       /         \\
      /           \\
";
        }

        private static string GetDefaultEnemyArt()
        {
            return @"
        .---.
       /     \\
      | () () |
       \\  ^  /
        |||||
   ____/     \\____
  /   __     __   \\
 /   /  \\   /  \\   \\
|   |    | |    |   |
|   |    | |    |   |
|   |    | |    |   |
/   /    / \\    \\   \\
|___|    /   \\    |___|
       |     |
       |     |
       |     |
      /       \\
     /         \\
";
        }

        /// <summary>
        /// Obtiene símbolo ASCII para un tipo de item
        /// </summary>
        public static string GetItemSymbol(Item item)
        {
            return item.Type switch
            {
                "Arma" => "⚔",
                "Armadura" => "🛡",
                "Poción" => "⚗",
                _ => "•"
            };
        }

        /// <summary>
        /// Obtiene símbolo ASCII para rareza de item
        /// </summary>
        public static string GetRaritySymbol(string rarity)
        {
            return rarity switch
            {
                "Comun" => "○",
                "Raro" => "◆",
                "Epico" => "★",
                "Mitico" => "✦",
                "Legendaria" => "◈",
                _ => "•"
            };
        }

        /// <summary>
        /// Crea un frame decorativo para texto
        /// </summary>
        public static string CreateFrame(string title, int width = 50)
        {
            string topBorder = "╔" + new string('═', width - 2) + "╗";
            string titleLine = $"║ {title.PadRight(width - 4)} ║";
            string bottomBorder = "╚" + new string('═', width - 2) + "╝";
            
            return $"{topBorder}\n{titleLine}\n{bottomBorder}";
        }

        /// <summary>
        /// Crea un separador decorativo
        /// </summary>
        public static string CreateSeparator(int width = 50, char character = '─')
        {
            return new string(character, width);
        }
    }
}
