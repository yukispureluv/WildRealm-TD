using UnityEngine;

namespace WildRealm
{
    // Auf einem Child-GameObject des Enemies
    // Braucht einen SpriteRenderer (weißer Balken) und ein Kind-Objekt für den Füllung
    public class HealthBar : MonoBehaviour
    {
        public Transform fillBar; // Child-Transform das skaliert wird
        private Vector3 originalScale;

        void Start()
        {
            if (fillBar != null)
                originalScale = fillBar.localScale;
        }

        public void SetHealth(float normalizedValue) // 0..1
        {
            if (fillBar == null) return;
            fillBar.localScale = new Vector3(
                originalScale.x * Mathf.Clamp01(normalizedValue),
                originalScale.y,
                originalScale.z
            );
        }

        // Healthbar dreht sich nie mit dem Sprite mit
        void LateUpdate()
        {
            transform.rotation = Quaternion.identity;
        }
    }
}
