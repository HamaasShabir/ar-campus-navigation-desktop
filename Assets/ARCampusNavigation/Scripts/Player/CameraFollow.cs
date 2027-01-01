using UnityEngine;
namespace ARCampusNavigation { public class CameraFollow:MonoBehaviour { public Transform target; public Vector3 offset=new Vector3(0,11,-15); public float smooth=5f; void LateUpdate(){if(!target)return; transform.position=Vector3.Lerp(transform.position,target.position+target.TransformDirection(offset),smooth*Time.deltaTime); transform.LookAt(target.position+Vector3.up*2);}}}
