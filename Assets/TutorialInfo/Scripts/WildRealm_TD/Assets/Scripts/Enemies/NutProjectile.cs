using UnityEngine;

namespace WildRealm
{
    public class NutProjectile : MonoBehaviour
    {
        public float speed = 6f;
        private Transform target;
        private float stunDuration;

        public void Init(Transform target, float stunDuration)
        {
            this.target = target;
            this.stunDuration = stunDuration;
        }

        void Update()
        {
            if (target == null)
            {
                Destroy(gameObject);
                return;
            }

            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
            transform.Rotate(0, 0, 360 * Time.deltaTime); // Rotation für visuellen Effekt

            if (Vector2.Distance(transform.position, target.position) < 0.15f)
                Hit();
        }

        void Hit()
        {
            Tower tower = target?.GetComponent<Tower>();
            tower?.ApplyStun(stunDuration);
            Destroy(gameObject);
        }
    }
}
