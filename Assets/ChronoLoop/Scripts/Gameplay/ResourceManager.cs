using UnityEngine;
using ChronoLoop.Data;
using ChronoLoop.Domain;

namespace ChronoLoop.Gameplay
{
    public sealed class ResourceManager : MonoBehaviour
    {
        [SerializeField] private int startMana = 5;
        [SerializeField] private int startGold = 100;
        [SerializeField, Min(0f)] private float manaPerSecond = 1f;
        public RunEconomy Wallet { get; private set; }
        private float manaClock;

        private void Awake() => Wallet = new RunEconomy(startMana, startGold);

        private void Update()
        {
            if (Wallet == null || manaPerSecond <= 0f || Time.timeScale <= 0f) return;
            manaClock += Time.deltaTime * manaPerSecond;
            int amount = Mathf.FloorToInt(manaClock);
            if (amount <= 0) return;
            manaClock -= amount;
            Wallet.AddMana(amount);
        }

        public void ResetForNewRun()
        {
            Wallet = new RunEconomy(startMana, startGold);
            manaClock = 0f;
        }

        public bool CanPlay(TileDataSO card) => card != null && Wallet != null && Wallet.CanSpendMana(card.manaCost);
        public bool TrySpendMana(int amount) => Wallet != null && Wallet.SpendMana(amount);
        public void BurnCard() => Wallet?.AddMana(2);
    }
}
