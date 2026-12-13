using UnityEngine;
namespace Aquila {
 [System.Serializable] public class AquilaUnitData {
  public string UnitName="Légionnaire"; public int Cost=60, MaxHealth=130, Damage=18; public float Speed=3.2f, Range=1.7f, AttackRate=1.0f; public Color Tint=new Color(.72f,.76f,.84f);
  public static AquilaUnitData Archer(){ return new AquilaUnitData{UnitName="Archer",Cost=85,MaxHealth=85,Damage=13,Speed=3.0f,Range=7f,AttackRate=1.25f,Tint=new Color(.25f,.65f,.3f)}; }
  public static AquilaUnitData Legionnaire(){ return new AquilaUnitData(); }
 }
}
