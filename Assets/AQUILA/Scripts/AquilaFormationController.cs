using UnityEngine;
namespace Aquila {
 public class AquilaFormationController : MonoBehaviour {
  public enum Formation { Line, Phalanx, Column, Wedge }
  public Formation Current=Formation.Line;
  public void Apply(AquilaUnit[] units){ if(units==null)return; for(int i=0;i<units.Length;i++){if(!units[i])continue; Vector3 offset=Current switch { Formation.Line=>new Vector3(0,0,(i-(units.Length-1)*.5f)*1.35f), Formation.Phalanx=>new Vector3(-(i/4)*1.15f,0,(i%4-1.5f)*1.15f), Formation.Column=>new Vector3(-(i)*1.2f,0,0), _=>new Vector3(-(i/2)*1.2f,0,(i%2==0?1:-1)*(i/2)*.8f)}; units[i].transform.position+=offset; } }
 }
}
