using UnityEngine;
namespace ARCampusNavigation { public class AnimatorController:MonoBehaviour { public Animator animator; void Start(){if(!animator)animator=GetComponent<Animator>();} public void PlayAnimation(){if(animator)animator.SetBool("mb",true);} public void StopAnimation(){if(animator)animator.SetBool("mb",false);} } }
