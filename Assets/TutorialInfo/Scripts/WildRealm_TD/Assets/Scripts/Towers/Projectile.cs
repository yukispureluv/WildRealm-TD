using UnityEngine;

namespace WildRealm
{
    public class Projectile : MonoBehaviour
    {
        public float speed = 10f;
        public float lifetime = 5f;

        private Enemy target;
        private float damage;

        public void Init(Enemy target, float damage)
        {
            this.target = target;
            this.damage = damage;
            Destroy(gameObject, lifetime);
        }

        void Update()
        {
            if (target == null)
            {
                Destroy(gameObject);
                return;
            }

            // Verfolge Gegner (Homing)
            Vector2 dir = (target.transform.position - transform.position).normalized;
            transform.position += (Vector3)(dir * speed * Time.deltaTime);

            // Rotiere in Flugrichtung
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);

            if (Vector2.Distance(transform.position, target.transform.position) < 0.15f)
                Hit();
        }

        void Hit()
        {
            target?.TakeDamage(damage);
            // TODO: Treffer-Partikel spawnen
            Destroy(gameObject);
        }
    }
}
