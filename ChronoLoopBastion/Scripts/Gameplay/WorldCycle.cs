using UnityEngine;using UnityEngine.Rendering.Universal;
namespace ChronoLoop.Gameplay {
 public sealed class DayNightCycle:MonoBehaviour {
  [SerializeField]Light2D globalLight;[SerializeField]float phaseSeconds=60;[SerializeField]Color day=new Color(1,.9f,.72f),night=new Color(.2f,.25f,.5f);float timer;public bool IsNight{get;private set;}public event System.Action<bool> PhaseChanged;
  void Update(){if(!globalLight||phaseSeconds<=0)return;timer+=Time.deltaTime;float t=timer%(phaseSeconds*2);bool n=t>=phaseSeconds;if(n!=IsNight){IsNight=n;PhaseChanged?.Invoke(n);}float blend=n?(t-phaseSeconds)/phaseSeconds:1-t/phaseSeconds;globalLight.color=Color.Lerp(day,night,blend);globalLight.intensity=Mathf.Lerp(1,.35f,n?blend:1-blend);}
 }
 public sealed class GameSpeed:MonoBehaviour {
  void Update(){if(Input.GetKeyDown(KeyCode.Space))Time.timeScale=Time.timeScale==0?1:0;}
  public void Pause(){Time.timeScale=0;}public void Normal(){Time.timeScale=1;}public void Fast(){Time.timeScale=2;}void OnDisable(){Time.timeScale=1;}
 }
}
