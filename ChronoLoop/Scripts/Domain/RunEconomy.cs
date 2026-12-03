using System;
using UnityEngine;
namespace ChronoLoop.Domain {
 [Serializable] public sealed class RunEconomy {
  [SerializeField] int mana=5,gold=100,shards;
  public int Mana=>mana; public int Gold=>gold; public int Shards=>shards;
  public event Action Changed;
  public bool SpendMana(int n)=>Spend(ref mana,n); public bool SpendGold(int n)=>Spend(ref gold,n);
  bool Spend(ref int v,int n){if(n<0||v<n)return false;v-=n;Changed?.Invoke();return true;}
  public void AddMana(int n){if(n>0){mana+=n;Changed?.Invoke();}}
  public void AddGold(int n){if(n>0){gold+=n;Changed?.Invoke();}}
  public void AddShards(int n){if(n>0){shards+=n;Changed?.Invoke();}}
 }
 public sealed class Entropy {
  int value; public int Value=>value; public event Action<int> Changed,RiftThreshold;
  public void AddRoad(int amount=5){int old=value;value=Mathf.Clamp(value+amount,0,100);Changed?.Invoke(value);foreach(int t in new[]{25,50,75})if(old<t&&value>=t)RiftThreshold?.Invoke(t);}
 }
}
