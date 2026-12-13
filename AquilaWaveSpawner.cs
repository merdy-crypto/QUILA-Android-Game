using UnityEngine;
namespace Aquila {
 public class AquilaWaveSpawner : MonoBehaviour {
  public float Interval=24; float timer=8; int wave; public Transform SpawnPoint;
  void Update(){if(AquilaGameManager.Instance?.IsFinished==true)return;timer-=Time.deltaTime;if(timer>0)return;timer=Interval;wave++;int count=2+wave;for(int i=0;i<count;i++){var go=GameObject.CreatePrimitive(PrimitiveType.Capsule);go.name="Raider wave "+wave;go.transform.position=(SpawnPoint?SpawnPoint.position:new Vector3(12,0,0))+new Vector3(0,0,i*1.3f);var u=go.AddComponent<AquilaUnit>();var data=new AquilaUnitData{UnitName="Raider",MaxHealth=90+wave*8,Damage=10+wave,Speed=2.5f,Range=1.6f,AttackRate=1.2f,Tint=Color.red};u.Initialize(false,data);} }
 }
}
