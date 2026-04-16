using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace WildRealm
{
    public enum TargetMode { First, Last, Strongest, Closest }

    public class Tower : MonoBehaviour
    {
        [Header("Tower Stats")]
        public string towerName = "Basic Tower";
        public float damage = 20f;
        public float range = 4f;
        public float fireRate = 1f; // Schüsse pro Sekunde
        public int cost = 50;
        public int upgradeCost = 75;

        [Header("Projectile")]
        public GameObject projectilePrefab;
        public Transform firePoint;

        [Header("Targeting")]
        public TargetMode targetMode = TargetMode.First;

        [Header("State")]
        public bool isStunned = false;

        private float fireCooldown = 0f;
        private Enemy currentTarget;

        // Für Upgrade-System
        private int upgradeLevel = 0;
        private const int MaxUpgradeLevel = 3;

        void Update()
        {
            if (isStunned) return;

            fireCooldown -= Time.deltaTime;
            FindTarget();

            if (currentTarget != null)
            {
                AimAtTarget();

                if (fireCooldown <= 0f)
                {
                    Shoot();
                    fireCooldown = 1f / fireRate;
                }
            }
        }

        void FindTarget()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range, LayerMask.GetMask("Enemy"));

            if (hits.Length == 0)
            {
                currentTarget = null;
                return;
            }

            Enemy best = null;

            switch (targetMode)
            {
                case TargetMode.First:
                    best = GetFirstEnemy(hits);
                    break;
                case TargetMode.Last:
                    best = GetLastEnemy(hits);
                    break;
                case TargetMode.Strongest:
                    best = GetStrongestEnemy(hits);
                    break;
                case TargetMode.Closest:
                    best = GetClosestEnemy(hits);
                    break;
            }

            currentTarget = best;
        }

        Enemy GetClosestEnemy(Collider2D[] hits)
        {
            Enemy closest = null;
            float minDist = Mathf.Infinity;
            foreach (var h in hits)
            {
                Enemy e = h.GetComponent<Enemy>();
                if (e == null) continue;
                float d = Vector2.Distance(transform.position, e.transform.position);
                if (d < minDist) { minDist = d; closest = e; }
            }
            return closest;
        }

        Enemy GetStrongestEnemy(Collider2D[] hits)
        {
            Enemy strongest = null;
            float maxHP = -1;
            foreach (var h in hits)
            {
                Enemy e = h.GetComponent<Enemy>();
                if (e == null) continue;
                if (e.currentHealth > maxHP) { maxHP = e.currentHealth; strongest = e; }
            }
            return strongest;
        }

        // First/Last basieren auf Waypoint-Index (nächstes Ziel = "First")
        Enemy GetFirstEnemy(Collider2D[] hits)
        {
            // Placeholder: nimm einfach closest als "First" bis Waypoint-System steht
            return GetClosestEnemy(hits);
        }

        Enemy GetLastEnemy(Collider2D[] hits)
        {
            return GetStrongestEnemy(hits); // Placeholder
        }

        void AimAtTarget()
        {
            if (currentTarget == null) return;
            Vector2 dir = currentTarget.transform.position - transform.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        void Shoot()
        {
            if (projectilePrefab == null || firePoint == null) return;

            GameObject proj = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
            Projectile projScript = proj.GetComponent<Projectile>();
            projScript?.Init(currentTarget, damage);
        }

        public void ApplyStun(float duration)
        {
            StartCoroutine(StunCoroutine(duration));
        }

        IEnumerator StunCoroutine(float duration)
        {
            isStunned = true;
            // TODO: Visuelles Stun-Feedback (z.B. Sprite-Farbe ändern)
            yield return new WaitForSeconds(duration);
            isStunned = false;
        }

        public bool CanUpgrade() => upgradeLevel < MaxUpgradeLevel;

        public bool TryUpgrade()
        {
            if (!CanUpgrade()) return false;
            if (!CurrencyManager.Instance.SpendGold(upgradeCost)) return false;

            upgradeLevel++;
            damage *= 1.3f;
            range *= 1.1f;
            fireRate *= 1.2f;
            upgradeCost = Mathf.RoundToInt(upgradeCost * 1.5f);

            Debug.Log($"[Tower] {towerName} upgraded to level {upgradeLevel}!");
            return true;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = isStunned ? Color.gray : Color.cyan;
            Gizmos.DrawWireSphere(transform.position, range);
        }
    }
}
