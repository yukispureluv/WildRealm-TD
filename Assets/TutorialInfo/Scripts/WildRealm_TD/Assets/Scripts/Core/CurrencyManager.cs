using UnityEngine;
using UnityEngine.Events;

namespace WildRealm
{
    public class CurrencyManager : MonoBehaviour
    {
        public static CurrencyManager Instance;

        [Header("Starting Gold")]
        public int startingGold = 150;

        private int currentGold;

        public UnityEvent<int> OnGoldChanged;

        public int CurrentGold => currentGold;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
        }

        void Start()
        {
            ResetGoldToDifficulty();
        }

        public void ResetGoldToDifficulty()
        {
            currentGold = GameMenuState.StartingGold;
            OnGoldChanged?.Invoke(currentGold);
        }

        public void AddGold(int amount)
        {
            currentGold += amount;
            OnGoldChanged?.Invoke(currentGold);
        }

        public bool SpendGold(int amount)
        {
            if (currentGold < amount)
            {
                Debug.Log("[Currency] Nicht genug Gold!");
                return false;
            }
            currentGold -= amount;
            OnGoldChanged?.Invoke(currentGold);
            return true;
        }

        public bool CanAfford(int amount) => currentGold >= amount;
    }
}
