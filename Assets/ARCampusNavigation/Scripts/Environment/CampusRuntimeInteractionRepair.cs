using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ARCampusNavigation {
/// Runtime safety net: keeps desktop movement keys independent from UI selection.
public class CampusRuntimeInteractionRepair : MonoBehaviour {
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void ConfigureScene() {
        EventSystem eventSystem = Object.FindObjectOfType<EventSystem>();
        if (eventSystem != null) eventSystem.sendNavigationEvents = false;

        foreach (Button button in Object.FindObjectsOfType<Button>()) {
            Navigation navigation = button.navigation;
            navigation.mode = Navigation.Mode.None;
            button.navigation = navigation;
        }
        foreach (Animator animator in Object.FindObjectsOfType<Animator>())
            animator.applyRootMotion = false;
        foreach (TextMesh label in Object.FindObjectsOfType<TextMesh>())
            if (label.GetComponent<CameraFacingLabel>() == null)
                label.gameObject.AddComponent<CameraFacingLabel>();
    }
}
}
