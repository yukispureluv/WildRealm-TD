using UnityEngine;
using System.Collections;

namespace WildRealm
{
    public class Enemy : MonoBehaviour
    {
        [Header("Stats")]
        public float maxHealth = 100f;
        public float moveSpeed = 2f;
        public int reward = 10; // Gold on death

        [Header("Status")]
        public float currentHealth;
        public bool isStunned = false;
        public bool isSlowed = false;

        private float slowMultiplier = 1f;
        private Transform[] waypoints;
        private int waypointIndex = 0;

        private HealthBar healthBar;

        public delegate void EnemyDiedEvent(Enemy enemy);
        public static event EnemyDiedEvent OnEnemyDied;

        public delegate void EnemyReachedGoalEvent(Enemy enemy);
        public static event EnemyReachedGoalEvent OnEnemyReachedGoal;

        void Start()
        {
            maxHealth *= GameMenuState.EnemyHealthMultiplier;
            moveSpeed *= GameMenuState.EnemySpeedMultiplier;
            reward = Mathf.Max(1, Mathf.RoundToInt(reward * GameMenuState.EnemyRewardMultiplier));
            currentHealth = maxHealth;
            healthBar = GetComponentInChildren<HealthBar>();
        }

        public void SetWaypoints(Transform[] points)
        {
            waypoints = points;
            if (waypoints.Length > 0)
                transform.position = waypoints[0].position;
        }

        protected virtual void Update()
        {
            if (isStunned || waypoints == null || waypoints.Length == 0) return;
            MoveAlongPath();
        }

        void MoveAlongPath()
        {
            if (waypointIndex >= waypoints.Length)
            {
                ReachedGoal();
                return;
            }

            Transform target = waypoints[waypointIndex];
            float speed = moveSpeed * slowMultiplier;
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

            // Flip sprite based on movement direction
            Vector2 dir = (target.position - transform.position);
            if (dir.x != 0)
                transform.localScale = new Vector3(dir.x > 0 ? 1 : -1, 1, 1);

            if (Vector2.Distance(transform.position, target.position) < 0.05f)
                waypointIndex++;
        }

        public void TakeDamage(float amount)
        {
            currentHealth -= amount;
            healthBar?.SetHealth(currentHealth / maxHealth);

            if (currentHealth <= 0)
                Die();
        }

        public void ApplyStun(float duration)
        {
            StartCoroutine(StunCoroutine(duration));
        }

        public void ApplySlow(float multiplier, float duration)
        {
            StartCoroutine(SlowCoroutine(multiplier, duration));
        }

        IEnumerator StunCoroutine(float duration)
        {
            isStunned = true;
            yield return new WaitForSeconds(duration);
            isStunned = false;
        }

        IEnumerator SlowCoroutine(float multiplier, float duration)
        {
            isSlowed = true;
            slowMultiplier = multiplier;
            yield return new WaitForSeconds(duration);
            slowMultiplier = 1f;
            isSlowed = false;
        }

        void Die()
        {
            CurrencyManager.Instance?.AddGold(reward);
            OnEnemyDied?.Invoke(this);
            Destroy(gameObject);
        }

        void ReachedGoal()
        {
            OnEnemyReachedGoal?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
