namespace Maleficio
{
    public static class App
    {
        /// <summary>
        /// Punto de entrada real del juego.
        /// </summary>
        public static async Task StartGame()
        {
            ShowTitle();
            int min = 1, max = 3;

            while (true)
            {
                ShowMainMenu();
                string? input = Console.ReadLine();
                if (!TryParseInput(input, min, max, out int option))
                {
                    Console.WriteLine($"Opción no válida, debes ingresar un número entre {min} y {max}");
                    PrintKeyPressToContinue();
                    Console.Clear();
                    continue;
                }

                Console.Clear();
                
                switch (option)
                {
                    case 1:
                        StartNewGame();
                        break;

                    case 2:
                        LoadGame();
                        break;

                    case 3:
                        ShowExitMessage();
                        Environment.Exit(0);
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Inténtalo de nuevo.");
                        PrintKeyPressToContinue();
                        Console.Clear();
                        break;
                }
            }
        }
    }
}