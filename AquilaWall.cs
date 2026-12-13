using UnityEngine;
namespace Aquila {
 public class AquilaWall : MonoBehaviour {
  public int Health=450; public bool IsPlayer;
  public void Damage(int value){ if(Health<=0)return; Health-=value; if(Health<=0){ foreach(Transform child in transform) child.SetParent(null); Destroy(gameObject); } else { transform.localScale=new Vector3(1,Mathf.Lerp(.25f,1f,Health/450f),1); } }
 }
}
