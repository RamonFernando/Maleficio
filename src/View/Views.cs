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
            Console.WriteLine(@"1. Nuevo Juego");
            Console.WriteLine(@"2. Cargar Juego");
            Console.WriteLine(@"3. Salir");
            Console.Write("Seleccione una opción: ");
        }

        public static void ShowMenuCombat()
        {
            Console.WriteLine("\nElige una acción:");
            Console.WriteLine("1. Atacar");
            Console.WriteLine("2. Defender");
            Console.WriteLine("3. Usar poción");
            Console.WriteLine("4. Huir");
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
            int barLength = 20;
            if(maxHealth <= 0) maxHealth = Math.Max(currentHealth, 1);

            double percentage = (double)currentHealth / maxHealth * 100;

            int filledLength = (int)Math.Round(
                (double)currentHealth / maxHealth * barLength);

            filledLength = Math.Clamp(filledLength, 0, barLength);

            ConsoleColor barColor = percentage switch
            {
                >= 80 => ConsoleColor.Blue,
                >= 50 => ConsoleColor.Green,
                >= 20 => ConsoleColor.Yellow,
                _ => ConsoleColor.Red
            };

            Console.WriteLine(name);

            Console.ForegroundColor = barColor;
            Console.Write("[");
            Console.Write(new string('█', filledLength));
            Console.ResetColor();
            Console.Write(new string('░', barLength - filledLength));
            Console.WriteLine($"] {currentHealth}/{maxHealth}\n");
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