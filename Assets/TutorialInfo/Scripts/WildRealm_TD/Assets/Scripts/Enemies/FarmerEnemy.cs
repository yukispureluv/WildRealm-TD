using UnityEngine;

namespace WildRealm
{
    // Leichter Gegner - Map 1 (Farm)
    // Sprüht Pestizide → stunnt Türme in der Nähe
    public class FarmerEnemy : Enemy
    {
        [Header("Farmer Special")]
        public float pesticideRadius = 1.5f;
        public float pesticideInterval = 5f;
        public float pesticideStunDuration = 1.5f;

        private float pesticideTimer = 0f;

        protected override void Update()
        {
            base.Update();

            pesticideTimer += Time.deltaTime;
            if (pesticideTimer >= pesticideInterval)
            {
                SprayPesticide();
                pesticideTimer = 0f;
            }
        }

        void SprayPesticide()
        {
            // Stunnt alle Türme im Radius
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, pesticideRadius, LayerMask.GetMask("Tower"));
            foreach (var hit in hits)
            {
                Tower tower = hit.GetComponent<Tower>();
                tower?.ApplyStun(pesticideStunDuration);
            }

            // Visuelles Feedback (Particle oder Animation)
            Debug.Log($"[Farmer] Spraying pesticide! Stunned {hits.Length} towers.");
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, pesticideRadius);
        }
    }
}
