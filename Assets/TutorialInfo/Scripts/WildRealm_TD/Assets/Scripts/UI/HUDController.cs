using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace WildRealm
{
    public class HUDController : MonoBehaviour
    {
        [Header("Gold")]
        public TextMeshProUGUI goldText;

        [Header("Lives")]
        public TextMeshProUGUI livesText;
        public int maxLives = 20;
        private int currentLives;

        [Header("Wave")]
        public TextMeshProUGUI waveText;
        public Button nextWaveButton;

        void Start()
        {
            ResetLivesToDifficulty();

            // Gold-Änderungen zuhören
            CurrencyManager.Instance?.OnGoldChanged.AddListener(UpdateGoldUI);
            UpdateGoldUI(CurrencyManager.Instance?.CurrentGold ?? 0);
        }

        public void ResetLivesToDifficulty()
        {
            currentLives = GameMenuState.StartingLives;
            UpdateLivesUI();
        }

        void OnEnable()
        {
            WaveManager.OnWaveStarted += HandleWaveStarted;
            WaveManager.OnWaveCompleted += HandleWaveCompleted;
            WaveManager.OnLevelCompleted += HandleLevelCompleted;
            Enemy.OnEnemyReachedGoal += HandleEnemyGoal;
        }

        void OnDisable()
        {
            WaveManager.OnWaveStarted -= HandleWaveStarted;
            WaveManager.OnWaveCompleted -= HandleWaveCompleted;
            WaveManager.OnLevelCompleted -= HandleLevelCompleted;
            Enemy.OnEnemyReachedGoal -= HandleEnemyGoal;
        }

        void UpdateGoldUI(int gold)
        {
            if (goldText != null)
                goldText.text = $"🪙 {gold}";
        }

        void UpdateLivesUI()
        {
            if (livesText != null)
                livesText.text = $"❤ {currentLives}";
        }

        void HandleWaveStarted(int index)
        {
            if (waveText != null)
                waveText.text = $"Wave {index + 1} / {WaveManager.Instance?.waves.Count} ({GameMenuState.Difficulty})";
            if (nextWaveButton != null)
                nextWaveButton.interactable = false;
        }

        void HandleWaveCompleted(int index)
        {
            if (nextWaveButton != null)
                nextWaveButton.interactable = true;
        }

        void HandleLevelCompleted()
        {
            if (waveText != null)
                waveText.text = "Level Geschafft! 🎉";
            if (nextWaveButton != null)
                nextWaveButton.gameObject.SetActive(false);
        }

        void HandleEnemyGoal(Enemy e)
        {
            currentLives--;
            UpdateLivesUI();

            if (currentLives <= 0)
                GameOver();
        }

        void GameOver()
        {
            Debug.Log("[HUD] Game Over!");
            // TODO: Game Over Screen anzeigen
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
            );
        }

        // Button onClick
        public void OnNextWavePressed()
        {
            WaveManager.Instance?.StartNextWave();
        }
    }
}
