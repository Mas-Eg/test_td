using UnityEngine;

namespace ChronoLoop.Gameplay
{
    public sealed class CitadelHealth : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maxHp = 20;
        public int HP { get; private set; }
        public int MaxHP => maxHp;
        public event System.Action<int> Changed;
        public event System.Action Fallen;

        private void Awake() => HP = Mathf.Max(1, maxHp);
        public void Damage(int amount)
        {
            if (amount <= 0 || HP <= 0) return;
            HP = Mathf.Max(0, HP - amount);
            Changed?.Invoke(HP);
            if (HP == 0) Fallen?.Invoke();
        }
        public void ResetHealth()
        {
            HP = Mathf.Max(1, maxHp);
            Changed?.Invoke(HP);
        }
        public void Restore(int amount)
        {
            if (amount <= 0 || HP <= 0) return;
            HP = Mathf.Min(maxHp, HP + amount);
            Changed?.Invoke(HP);
        }
    }
}
