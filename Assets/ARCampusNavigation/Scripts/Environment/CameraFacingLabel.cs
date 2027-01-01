using UnityEngine;

namespace ARCampusNavigation {
/// Keeps a world-space campus label readable from the active player camera.
public class CameraFacingLabel : MonoBehaviour {
    void LateUpdate() {
        Camera camera = Camera.main;
        if (camera == null) return;
        Vector3 towardCamera = camera.transform.position - transform.position;
        towardCamera.y = 0f;
        if (towardCamera.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.LookRotation(towardCamera, Vector3.up);
    }
}
}
