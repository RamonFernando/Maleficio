namespace Maleficio
{
    public class GameState
    {
        public List<Room> Dungeon { get; set; } = new();
        public int CurrentRoomIndex { get; set; }
        public Player Player { get; set; } = new();
        public Stats Stats { get; set; } = new();
    }
}