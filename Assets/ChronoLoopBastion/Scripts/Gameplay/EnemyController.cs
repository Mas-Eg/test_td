using System.Collections.Generic;
using UnityEngine;
using ChronoLoop.Data;

namespace ChronoLoop.Gameplay
{
    public sealed class EnemyController : MonoBehaviour
    {
        private EnemyDataSO data;
        private IReadOnlyList<Vector3> path;
        private CitadelHealth citadel;
        private ResourceManager resources;
        private int pathIndex;
        private float hp;
        private bool blocked;

        public bool Alive => hp > 0f && data != null;
        public EnemyDataSO Data => data;
        public float CurrentHealth => Mathf.Max(0f, hp);

        public void Init(EnemyDataSO enemyData, IReadOnlyList<Vector3> route, float hpMultiplier = 1f,
            CitadelHealth targetCitadel = null, ResourceManager resourceManager = null)
        {
            if (enemyData == null || route == null || route.Count < 2)
            {
                Debug.LogError("EnemyController requires enemy data and a route with at least two points.", this);
                hp = 0f;
                return;
            }
            data = enemyData;
            ChronoLoop.ModelMaterialBinder.Apply(gameObject, "Enemy");
            path = route;
            citadel = targetCitadel;
            resources = resourceManager;
            hp = Mathf.Max(1f, data.hp * Mathf.Max(0.01f, hpMultiplier));
            pathIndex = 1;
            transform.position = path[0];
        }

        private void Update()
        {
            if (!Alive || blocked || path == null || pathIndex >= path.Count) return;
            transform.position = Vector3.MoveTowards(transform.position, path[pathIndex], data.speed * Time.deltaTime);
            if (Vector3.Distance(transform.position, path[pathIndex]) >= 0.04f) return;
            pathIndex++;
            if (pathIndex < path.Count) return;
            citadel?.Damage(1);
            Destroy(gameObject);
        }

        public void SetBlocked(bool value) => blocked = value;

        public void Hit(float damage, bool magic)
        {
            if (!Alive || data == null || damage <= 0f) return;
            float armor = magic ? data.magicalArmor : data.physicalArmor;
            float applied = Mathf.Max(0f, damage - Mathf.Max(0f, armor));
            if (applied <= 0f) return;
            hp -= applied;
            if (hp > 0f) return;
            if (resources != null) resources.Wallet?.AddGold(data.goldReward);
            Destroy(gameObject);
        }
    }
}
