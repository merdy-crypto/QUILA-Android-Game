using System.Collections.Generic; using UnityEngine;
namespace Aquila {
 public class AquilaRecruitment : MonoBehaviour {
  public int Gold=500; public Transform ReservePoint, SpawnPoint; public List<AquilaUnit> Reserve=new(); public AquilaFormationController Formations;
  public bool Recruit(AquilaUnitData data){if(Gold<data.Cost)return false;Gold-=data.Cost;var u=CreateUnit(data,false);u.Deployed=false;u.transform.position=ReservePoint?ReservePoint.position:Vector3.zero;Reserve.Add(u);return true;}
  AquilaUnit CreateUnit(AquilaUnitData data,bool deployed){var go=GameObject.CreatePrimitive(PrimitiveType.Capsule);go.name=data.UnitName;var u=go.AddComponent<AquilaUnit>();u.Initialize(true,data);u.Deployed=deployed;return u;}
  public void Deploy(){int count=Reserve.Count;for(int i=0;i<count;i++){var u=Reserve[i];if(!u)continue;u.Deployed=true;u.transform.position=(SpawnPoint?SpawnPoint.position:new Vector3(-10,0,0))+new Vector3(0,0,(i-count*.5f)*1.25f);}Reserve.Clear();}
  public void RetreatAll(){foreach(var u in FindObjectsByType<AquilaUnit>(FindObjectsSortMode.None))if(u.IsPlayer)u.SetRetreat(true);}
  public void AdvanceAll(){foreach(var u in FindObjectsByType<AquilaUnit>(FindObjectsSortMode.None))if(u.IsPlayer)u.SetRetreat(false);}
 }
}
