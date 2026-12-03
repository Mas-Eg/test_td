using System.Collections; using System.Collections.Generic; using UnityEngine; using ChronoLoop.Data;
namespace ChronoLoop.Gameplay {
 public sealed class CitadelHealth:MonoBehaviour { [SerializeField]int maxHp=20;public int HP{get;private set;}public event System.Action<int> Changed;public event System.Action Fallen;void Awake(){HP=maxHp;}public void Damage(int n){HP=Mathf.Max(0,HP-n);Changed?.Invoke(HP);if(HP==0)Fallen?.Invoke();}}
 public sealed class EnemyController:MonoBehaviour {
  EnemyDataSO data;IReadOnlyList<Vector3> path;int index;float hp;bool blocked;
  public bool Alive=>hp>0;public EnemyDataSO Data=>data;
  public void Init(EnemyDataSO d,IReadOnlyList<Vector3> route,float multiplier=1){data=d;path=route;hp=d.hp*multiplier;index=0;if(path.Count>0)transform.position=path[0];}
  void Update(){if(blocked||path==null||index>=path.Count)return;transform.position=Vector3.MoveTowards(transform.position,path[index],data.speed*Time.deltaTime);if(Vector3.Distance(transform.position,path[index])<.04f){index++;if(index>=path.Count){FindFirstObjectByType<CitadelHealth>()?.Damage(1);Destroy(gameObject);}}}
  public void SetBlocked(bool v){blocked=v;}public void Hit(float damage,bool magic){float armor=magic?data.magicalArmor:data.physicalArmor;hp-=Mathf.Max(1,damage-armor);if(hp<=0){FindFirstObjectByType<ResourceManager>()?.Wallet.AddGold(data.goldReward);Destroy(gameObject);}}
 }
 public sealed class TowerController:MonoBehaviour {
  [SerializeField]TowerDataSO data;float cooldown;int level=1;
  void Update(){if(!data||data.attackType==AttackType.Barracks)return;cooldown-=Time.deltaTime;if(cooldown>0)return;EnemyController target=null;float best=float.MaxValue;foreach(var e in FindObjectsByType<EnemyController>(FindObjectsSortMode.None)){if(!e.Alive)continue;if(data.attackType==AttackType.Siege&&e.Data.movement==MovementType.Air)continue;float d=Vector2.Distance(transform.position,e.transform.position);if(d<=data.range&&d<best){best=d;target=e;}}if(target){target.Hit(data.damage,data.attackType==AttackType.Magic);cooldown=1/Mathf.Max(.05f,data.attacksPerSecond);}}
  public bool Upgrade(ResourceManager r){if(!data||!data.nextTier||!r.Wallet.SpendGold(data.upgradeCost))return false;data=data.nextTier;level++;return true;}
 }
 public sealed class WaveDirector:MonoBehaviour {
  [SerializeField]List<WaveConfigSO>waves=new List<WaveConfigSO>();[SerializeField]Transform spawn;[SerializeField]Transform routeEnd;[SerializeField]float intermission=8;
  public int CurrentWave{get;private set;}public event System.Action<int> WaveStarted,WaveCleared;
  IEnumerator Start(){foreach(var w in waves){yield return new WaitForSeconds(intermission);CurrentWave=w.wave;WaveStarted?.Invoke(CurrentWave);foreach(var s in w.spawns){yield return new WaitForSeconds(s.delay);for(int i=0;i<s.count;i++){var go=Instantiate(s.enemy.prefab,spawn.position,Quaternion.identity);var e=go.GetComponent<EnemyController>();e?.Init(s.enemy,new List<Vector3>{spawn.position,routeEnd.position},s.hpMultiplier);yield return new WaitForSeconds(s.interval);}}while(FindObjectsByType<EnemyController>(FindObjectsSortMode.None).Length>0)yield return null;WaveCleared?.Invoke(CurrentWave);}}
 }
}
