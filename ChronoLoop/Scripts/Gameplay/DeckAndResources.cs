using System.Collections.Generic; using UnityEngine; using ChronoLoop.Data; using ChronoLoop.Domain;
namespace ChronoLoop.Gameplay {
 public sealed class ResourceManager:MonoBehaviour {
  [SerializeField] int startMana=5,startGold=100; [SerializeField] float manaPerSecond=1; public RunEconomy Wallet{get;private set;} float manaClock;
  void Awake(){Wallet=new RunEconomy();Wallet.AddMana(startMana);Wallet.AddGold(startGold);}
  void Update(){manaClock+=Time.deltaTime*manaPerSecond;int n=Mathf.FloorToInt(manaClock);if(n>0){manaClock-=n;Wallet.AddMana(n);}}
  public bool CanPlay(TileDataSO t)=>t&&Wallet.SpendMana(t.manaCost); public void BurnCard()=>Wallet.AddMana(2);
 }
 public sealed class DeckController:MonoBehaviour {
  [SerializeField] List<TileDataSO> deck=new List<TileDataSO>();[SerializeField]int handLimit=5;[SerializeField]float drawEvery=4;
  readonly List<TileDataSO> pile=new List<TileDataSO>(),hand=new List<TileDataSO>();float clock;
  public IReadOnlyList<TileDataSO> Hand=>hand;public event System.Action HandChanged;
  void Start(){pile.AddRange(deck);Shuffle(pile);while(hand.Count<handLimit)Draw();}
  void Update(){if(hand.Count>=handLimit||pile.Count==0||Time.timeScale==0)return;clock+=Time.deltaTime;if(clock>=drawEvery){clock=0;Draw();}}
  public bool Play(int i,GridSystem grid,Vector2Int cell,ResourceManager resources){if(i<0||i>=hand.Count)return false;var card=hand[i];if(!resources.CanPlay(card))return false;if(!grid.Place(cell,card)){resources.Wallet.AddMana(card.manaCost);return false;}hand.RemoveAt(i);HandChanged?.Invoke();return true;}
  public void Burn(int i,ResourceManager r){if(i<0||i>=hand.Count)return;hand.RemoveAt(i);r.BurnCard();HandChanged?.Invoke();}
  bool Draw(){if(pile.Count==0)return false;hand.Add(pile[0]);pile.RemoveAt(0);HandChanged?.Invoke();return true;}
  static void Shuffle(List<TileDataSO> a){for(int i=a.Count-1;i>0;i--){int j=Random.Range(0,i+1);(a[i],a[j])=(a[j],a[i]);}}
 }
}
