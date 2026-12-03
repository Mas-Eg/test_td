using System; using System.Collections.Generic; using UnityEngine; using ChronoLoop.Data;
namespace ChronoLoop.Gameplay {
 public sealed class GridCell { public Vector2Int Pos{get;} public TileDataSO Tile{get;internal set;} public TowerController Tower{get;internal set;} public readonly HashSet<string> Buffs=new HashSet<string>(); public GridCell(Vector2Int p){Pos=p;} }
 public sealed class GridSystem:MonoBehaviour {
  [SerializeField] int width=12,height=8; [SerializeField] Vector2 origin;
  GridCell[,] cells; public event Action<Vector2Int> CellChanged;
  static readonly Vector2Int[] D={Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left};
  void Awake(){cells=new GridCell[width,height];for(int x=0;x<width;x++)for(int y=0;y<height;y++)cells[x,y]=new GridCell(new Vector2Int(x,y));}
  public bool InBounds(Vector2Int p)=>p.x>=0&&p.y>=0&&p.x<width&&p.y<height;
  public GridCell Get(Vector2Int p)=>InBounds(p)?cells[p.x,p.y]:null;
  public Vector3 ToWorld(Vector2Int p)=>transform.position+(Vector3)origin+new Vector3(p.x,p.y);
  public Vector2Int ToCell(Vector3 w){Vector3 p=w-transform.position-(Vector3)origin;return new Vector2Int(Mathf.RoundToInt(p.x),Mathf.RoundToInt(p.y));}
  public IEnumerable<GridCell> Neighbors(Vector2Int p){foreach(var d in D)if(InBounds(p+d))yield return cells[p.x+d.x,p.y+d.y];}
  public bool Place(Vector2Int p,TileDataSO tile){var c=Get(p);if(c==null||tile==null||c.Tile!=null||c.Tower!=null)return false;c.Tile=tile;EvaluateNeighbors(p);CellChanged?.Invoke(p);return true;}
  public void EvaluateNeighbors(Vector2Int p){var c=Get(p);if(c==null)return;int forests=0;foreach(var n in Neighbors(p))if(n.Tile&&n.Tile.type==TileType.Forest)forests++;if(c.Tile&&c.Tile.type==TileType.Forest&&forests>=2)c.Buffs.Add("AncientGrove");foreach(var n in Neighbors(p))CellChanged?.Invoke(n.Pos);}
  public bool IsRoadEndpoint(Vector2Int p){var c=Get(p);if(c?.Tile==null||c.Tile.type!=TileType.Road)return false;int count=0;foreach(var n in Neighbors(p))if(n.Tile&&n.Tile.type==TileType.Road)count++;return count<=1;}
 }
}
