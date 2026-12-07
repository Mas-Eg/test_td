using UnityEngine;
using System.Collections.Generic;
namespace ChronoLoop.Data {
 public enum TileType { Road, Forest, Mountain, Swamp, Crystal }
 public enum AttackType { Physical, Magic, Siege, Barracks }
 public enum MovementType { Ground, Air }
 [CreateAssetMenu(menuName="Chrono Loop/Tile Data")] public class TileDataSO:ScriptableObject {
  public string id, displayName; public TileType type; [Min(0)] public int manaCost; public GameObject visualPrefab; [TextArea] public string synergyRules;
 }
 [CreateAssetMenu(menuName="Chrono Loop/Tower Data")] public class TowerDataSO:ScriptableObject {
  public string id, displayName; public AttackType attackType; public int buildCost, upgradeCost=50; public float damage=10, attacksPerSecond=1, range=3; public GameObject prefab, projectilePrefab; public TowerDataSO nextTier;
 }
 [CreateAssetMenu(menuName="Chrono Loop/Enemy Data")] public class EnemyDataSO:ScriptableObject {
  public string id, displayName; public float hp=30, speed=1.5f, physicalArmor, magicalArmor; public int goldReward=5; public MovementType movement; public GameObject prefab;
 }
 [CreateAssetMenu(menuName="Chrono Loop/Wave Config")] public class WaveConfigSO:ScriptableObject {
  [System.Serializable] public class Spawn { public EnemyDataSO enemy; public int count=5; public float delay=1, interval=1, hpMultiplier=1; }
  public int wave=1; public bool bossWave; public List<Spawn> spawns=new List<Spawn>();
 }
}
