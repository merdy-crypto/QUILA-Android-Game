using UnityEngine;
namespace Aquila {
 public class AquilaDefenseTower : MonoBehaviour {
  public bool IsPlayer; public float Range=10, FireRate=1.2f; public int Damage=20; float timer;
  void Update(){timer-=Time.deltaTime;if(timer>0)return; AquilaUnit target=null;float best=Range;foreach(var u in FindObjectsByType<AquilaUnit>(FindObjectsSortMode.None))if(u.IsPlayer!=IsPlayer&&u.Health>0&&u.Deployed){float d=Vector3.Distance(transform.position,u.transform.position);if(d<best){best=d;target=u;}}if(target){target.TakeDamage(Damage);timer=FireRate;} }
 }
}
