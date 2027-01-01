using UnityEngine;
namespace ARCampusNavigation { public class AnimatorController:MonoBehaviour { public Animator animator; void Start(){if(!animator)animator=GetComponent<Animator>();} public void PlayAnimation(){} public void StopAnimation(){} } }
