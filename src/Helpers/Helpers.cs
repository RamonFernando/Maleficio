namespace Maleficio
{
    public static class Helpers
    {
        public static bool TryParseInput(string? input, int min, int max, out int num)
        {
            num = -1;
            if(string.IsNullOrWhiteSpace(input)) return false;
            return int.TryParse(input, out num) && num >= min && num <= max;
        }
        public static bool IsValidInputString(string? input)
        {
            return !string.IsNullOrWhiteSpace(input);
        }
        public static string NormalizeInput(string input)
        {
            return input.Trim().ToLowerInvariant();
        }
    }
}