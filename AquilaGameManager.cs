using UnityEngine;
using UnityEngine.UI;

namespace Aquila {
 public class AquilaGameManager : MonoBehaviour {
  public static AquilaGameManager Instance { get; private set; }
  public AquilaBase PlayerBase, EnemyBase;
  public Text StatusText;
  public bool IsFinished { get; private set; }
  void Awake(){ Instance=this; }
  public void CheckVictory(){ if(IsFinished) return; if(EnemyBase && EnemyBase.Health<=0) Finish("VICTOIRE — La forteresse ennemie est tombée !"); else if(PlayerBase && PlayerBase.Health<=0) Finish("DÉFAITE — Votre forteresse est tombée."); }
  void Finish(string message){ IsFinished=true; if(StatusText) StatusText.text=message; Time.timeScale=0f; }
 }
}
