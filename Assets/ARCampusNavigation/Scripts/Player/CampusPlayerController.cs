
using UnityEngine;
using UnityEngine.EventSystems;

namespace ARCampusNavigation
{
    public class CampusPlayerController : MonoBehaviour
    {
        public float moveSpeed = 6f;
        public float rotateSpeed = 100f;
        public float scaleSpeed = 0.5f;
        public float minScale = 0.65f;
        public float maxScale = 1.45f;

        private Vector3 initialPosition;
        private Quaternion initialRotation;
        private Vector3 initialScale;

        void Start()
        {
            initialPosition = transform.position;
            initialRotation = transform.rotation;
            initialScale = transform.localScale;
        }

        void Update()
        {
            // Read keyboard input
            float x = 0f;
            float z = 0f;

            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
                x += 1f;

            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
                x -= 1f;

            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
                z += 1f;

            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
                z -= 1f;

            Vector3 movement = new Vector3(x, 0f, z);

            // Clear UI keyboard selection when moving
            if (movement.sqrMagnitude > 0f)
            {
                if (EventSystem.current != null)
                    EventSystem.current.SetSelectedGameObject(null);

                movement.Normalize();

                // Move ONLY on the ground plane
                transform.position += movement * moveSpeed * Time.deltaTime;
            }

            // Optional rotation
            if (Input.GetKey(KeyCode.Q))
                transform.Rotate(Vector3.up, -rotateSpeed * Time.deltaTime);

            if (Input.GetKey(KeyCode.E))
                transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);

            // Optional scaling
            float scale = 0f;

            if (Input.GetKey(KeyCode.R))
                scale += 1f;

            if (Input.GetKey(KeyCode.F))
                scale -= 1f;

            if (scale != 0f)
            {
                float value = Mathf.Clamp(
                    transform.localScale.x + scale * scaleSpeed * Time.deltaTime,
                    minScale,
                    maxScale
                );

                transform.localScale = Vector3.one * value;
            }
        }

        public void ResetPlayer()
        {
            transform.position = initialPosition;
            transform.rotation = initialRotation;
            transform.localScale = initialScale;
        }
    }
}
