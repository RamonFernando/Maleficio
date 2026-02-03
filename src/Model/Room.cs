namespace Maleficio
{
    public class Room
    {
        public int Id { get; set; }
        public List<Enemy> Enemies { get; set; } = new();
        public List<Item> Items { get; set; } = new();
    }
}