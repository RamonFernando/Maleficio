namespace Maleficio
{
    public class GameState
    {
        public List<Room> Dungeon { get; set; } = new();
        public int CurrentRoomIndex { get; set; }
        public Player Player { get; set; } = new();
        public Stats Stats { get; set; } = new();
        /// <summary>True si el jugador completó el final verdadero (mató al jefe final y vio la revelación).</summary>
        public bool TrueEndingReached { get; set; }
        /// <summary>True si ya se mostró la revelación del Archi-Enemigo (tu lado bueno).</summary>
        public bool ArchiEnemyRevelationShown { get; set; }
    }
}