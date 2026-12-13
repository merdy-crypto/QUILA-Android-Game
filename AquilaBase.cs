using UnityEngine;
namespace Aquila {
 public class AquilaBase : MonoBehaviour {
  public int MaxHealth=1800; public int Health=1800; public bool IsPlayer;
  public void Damage(int amount){ if(Health<=0)return; Health=Mathf.Max(0,Health-amount); AquilaGameManager.Instance?.CheckVictory(); }
  void OnGUI(){ if(Camera.main==null)return; Vector3 p=Camera.main.WorldToScreenPoint(transform.position+Vector3.up*3.2f); if(p.z>0) GUI.Label(new Rect(p.x-65,Screen.height-p.y,130,22),(IsPlayer?"ALLIÉ":"ENNEMI")+"  "+Health+" HP"); }
 }
}
