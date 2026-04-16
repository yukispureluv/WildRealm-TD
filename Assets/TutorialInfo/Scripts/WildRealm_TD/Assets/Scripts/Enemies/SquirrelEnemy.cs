using UnityEngine;

namespace WildRealm
{
    // Schwerer Gegner - wirft Nüsse → stunnt Truppen/Türme
    public class SquirrelEnemy : Enemy
    {
        [Header("Squirrel Special")]
        public GameObject nutProjectilePrefab;
        public float throwRange = 4f;
        public float throwInterval = 3f;
        public float nutStunDuration = 2f;

        private float throwTimer = 0f;
        private Tower targetTower;

        protected override void Update()
        {
            base.Update();

            throwTimer += Time.deltaTime;

            if (throwTimer >= throwInterval)
            {
                TryThrowNut();
                throwTimer = 0f;
            }
        }

        void TryThrowNut()
        {
            // Suche nächsten Turm in Reichweite
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, throwRange, LayerMask.GetMask("Tower"));
            float closest = Mathf.Infinity;

            foreach (var hit in hits)
            {
                float dist = Vector2.Distance(transform.position, hit.transform.position);
                if (dist < closest)
                {
                    closest = dist;
                    targetTower = hit.GetComponent<Tower>();
                }
            }

            if (targetTower != null && nutProjectilePrefab != null)
            {
                GameObject nut = Instantiate(nutProjectilePrefab, transform.position, Quaternion.identity);
                NutProjectile nutScript = nut.GetComponent<NutProjectile>();
                nutScript?.Init(targetTower.transform, nutStunDuration);
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, throwRange);
        }
    }
}
