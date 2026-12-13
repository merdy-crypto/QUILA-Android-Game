using UnityEngine;
namespace Aquila {
 public class AquilaUnit : MonoBehaviour {
  public bool IsPlayer; public AquilaUnitData Data=new AquilaUnitData(); public int Health; public bool Deployed=true, Retreating;
  float attackClock; Renderer rend; AquilaBase targetBase;
  void Start(){ Health=Data.MaxHealth; rend=GetComponentInChildren<Renderer>(); if(rend) rend.material.color=IsPlayer?Data.Tint:new Color(.72f,.2f,.18f); }
  public void Initialize(bool player,AquilaUnitData data){ IsPlayer=player; Data=data; Health=data.MaxHealth; }
  public void SetRetreat(bool value){ Retreating=value; }
  void Update(){ if(!Deployed||Health<=0||AquilaGameManager.Instance?.IsFinished==true)return; AquilaUnit enemy=FindEnemy(); AquilaWall wall=FindWall(); AquilaBase b=IsPlayer?AquilaGameManager.Instance?.EnemyBase:AquilaGameManager.Instance?.PlayerBase;
   Transform destination=null; float distance=float.MaxValue; if(enemy){distance=Vector3.Distance(transform.position,enemy.transform.position); destination=enemy.transform;} else if(wall){distance=Vector3.Distance(transform.position,wall.transform.position); destination=wall.transform;} else if(b){distance=Vector3.Distance(transform.position,b.transform.position); destination=b.transform;}
   if(Retreating){ Vector3 home=IsPlayer?new Vector3(-12,0,0):new Vector3(12,0,0); Move(home); return; }
   if(destination==null)return; float attackRange=enemy?Data.Range:1.8f;
   if(distance>attackRange){ Move(destination.position); } else { attackClock-=Time.deltaTime; if(attackClock<=0){ attackClock=Data.AttackRate; if(enemy) enemy.TakeDamage(Data.Damage); else if(wall) wall.Damage(Data.Damage); else if(b) b.Damage(Data.Damage); } }
  }
  void Move(Vector3 p){ p.y=0; Vector3 d=p-transform.position; if(d.sqrMagnitude>.05f){ transform.position+=d.normalized*Data.Speed*Time.deltaTime; transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),8*Time.deltaTime); } }
  AquilaUnit FindEnemy(){ AquilaUnit best=null; float min=Data.Range+2; foreach(var u in FindObjectsByType<AquilaUnit>(FindObjectsSortMode.None)) if(u.IsPlayer!=IsPlayer&&u.Health>0&&u.Deployed){float d=Vector3.Distance(transform.position,u.transform.position);if(d<min){min=d;best=u;}} return best; }
  AquilaWall FindWall(){ AquilaWall best=null; float min=2.5f; foreach(var w in FindObjectsByType<AquilaWall>(FindObjectsSortMode.None)) if(w.IsPlayer!=IsPlayer){float d=Vector3.Distance(transform.position,w.transform.position);if(d<min){min=d;best=w;}} return best; }
  public void TakeDamage(int amount){Health-=amount;if(Health<=0)Destroy(gameObject);}
 }
}
