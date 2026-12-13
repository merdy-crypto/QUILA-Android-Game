using UnityEngine;
namespace Aquila { public class AquilaCameraSetup : MonoBehaviour { void Start(){if(Camera.main==null){var g=new GameObject("Main Camera");g.tag="MainCamera";var c=g.AddComponent<Camera>();g.transform.position=new Vector3(0,27,-24);g.transform.rotation=Quaternion.Euler(48,0,0);c.fieldOfView=55;} } } }
