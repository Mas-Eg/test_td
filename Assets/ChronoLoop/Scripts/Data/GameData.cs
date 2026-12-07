namespace ChronoLoop.Data
{
    // Shared enums only. Unity-serializable ScriptableObject types live in
    // individual files with matching names.
    public enum TileType { Road, Forest, Mountain, Swamp, Crystal }
    public enum AttackType { Physical, Magic, Siege, Barracks }
    public enum MovementType { Ground, Air }
}
