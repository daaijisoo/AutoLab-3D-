using UnityEngine;

namespace AutoLab.Lab
{
    [RequireComponent(typeof(Camera))]
    public sealed class InteractionRaycaster : MonoBehaviour
    {
        [SerializeField] private float interactionDistance = 4f;

        private Camera playerCamera;
        private InteractableTarget focusedTarget;

        private void Awake()
        {
            playerCamera = GetComponent<Camera>();
        }

        private void Update()
        {
            var ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            InteractableTarget nextTarget = null;

            if (Physics.Raycast(ray, out var hit, interactionDistance))
            {
                nextTarget = hit.collider.GetComponentInParent<InteractableTarget>();
            }

            if (nextTarget == focusedTarget)
            {
                return;
            }

            if (focusedTarget != null)
            {
                focusedTarget.SetFocused(false);
            }

            focusedTarget = nextTarget;
            if (focusedTarget != null)
            {
                focusedTarget.SetFocused(true);
            }
        }
    }
}
