using UnityEngine;
namespace Aquila { public class AquilaSelection : MonoBehaviour { public AquilaUnit Selected; void Update(){if(Input.GetMouseButtonDown(0)){var ray=Camera.main.ScreenPointToRay(Input.mousePosition);if(Physics.Raycast(ray,out var hit,300)){var u=hit.collider.GetComponentInParent<AquilaUnit>();if(u&&u.IsPlayer)Selected=u;}}} }
