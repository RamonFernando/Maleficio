namespace Maleficio
{
    public static class RoomInfoService
    {
        public static IEnumerable<Enemy> GetEnemiesOrdered(Room room)
        {
            return room.Enemies
                .OrderByDescending(e => e.Health);
        }

        public static IEnumerable<Item> GetObjectsOrdered(Room room)
        {
            return room.Items
                .OrderByDescending(i => i.Value);
        }

        public static IEnumerable<(string Type, int Count)> GetEnemyCountByType(Room room)
        {
            return room.Enemies
                .GroupBy(e => e.Type)
                .Select(g => (g.Key, g.Count()));
        }
    }
}
