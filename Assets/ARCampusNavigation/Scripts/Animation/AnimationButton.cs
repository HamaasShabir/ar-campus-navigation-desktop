using UnityEngine;
namespace ARCampusNavigation { public class AnimationButton:MonoBehaviour { public AnimatorController character; public void StartAnimation(){character.PlayAnimation();} public void StopAnimation(){character.StopAnimation();} } }
