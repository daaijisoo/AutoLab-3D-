using UnityEngine;

namespace AutoLab.Lab
{
    [RequireComponent(typeof(Renderer))]
    public sealed class InteractableTarget : MonoBehaviour
    {
        [SerializeField] private Color focusColor = new Color(0.1f, 0.85f, 1f);

        private Renderer targetRenderer;
        private Color originalColor;

        private void Awake()
        {
            targetRenderer = GetComponent<Renderer>();
            originalColor = targetRenderer.material.color;
        }

        public void SetFocused(bool focused)
        {
            targetRenderer.material.color = focused ? focusColor : originalColor;
        }
    }
}
