using System.Collections.Generic;
using UnityEngine;
using ChronoLoop.Data;

namespace ChronoLoop.Gameplay
{
    public sealed class DeckController : MonoBehaviour
    {
        [SerializeField] private List<TileDataSO> startingDeck = new List<TileDataSO>();
        [SerializeField, Min(1)] private int handLimit = 5;
        [SerializeField, Min(0.1f)] private float drawEvery = 4f;
        private readonly List<TileDataSO> drawPile = new List<TileDataSO>();
        private readonly List<TileDataSO> discardPile = new List<TileDataSO>();
        private readonly List<TileDataSO> hand = new List<TileDataSO>();
        private float drawClock;

        public IReadOnlyList<TileDataSO> Hand => hand;
        public event System.Action HandChanged;

        private void Start()
        {
            drawPile.AddRange(startingDeck);
            Shuffle(drawPile);
            while (hand.Count < handLimit && Draw()) { }
        }

        public void ResetDeck()
        {
            drawPile.Clear();
            discardPile.Clear();
            hand.Clear();
            drawClock = 0f;
            drawPile.AddRange(startingDeck);
            Shuffle(drawPile);
            while (hand.Count < handLimit && Draw()) { }
        }

        private void Update()
        {
            if (hand.Count >= handLimit || Time.timeScale <= 0f) return;
            drawClock += Time.deltaTime;
            if (drawClock < drawEvery) return;
            drawClock = 0f;
            Draw();
        }

        public bool Play(int index, Vector2Int target, GridSystem grid, RoadBuilder roads, ResourceManager resources)
        {
            if (index < 0 || index >= hand.Count || grid == null || resources == null) return false;
            TileDataSO card = hand[index];
            if (!resources.CanPlay(card)) return false;

            bool placed;
            switch (card.type)
            {
                case TileType.Road:
                    placed = roads != null && roads.TryExtend(target, card.visualPrefab);
                    break;
                case TileType.Forest:
                    placed = grid.TryPlace(target, TileKind.Forest, card.visualPrefab);
                    break;
                case TileType.Mountain:
                    placed = grid.TryPlace(target, TileKind.Mountain, card.visualPrefab);
                    break;
                case TileType.Swamp:
                    placed = grid.TryPlace(target, TileKind.Swamp, card.visualPrefab);
                    break;
                case TileType.Crystal:
                    placed = grid.TryPlace(target, TileKind.Crystal, card.visualPrefab);
                    break;
                default:
                    placed = false;
                    break;
            }

            if (!placed || !resources.TrySpendMana(card.manaCost)) return false;
            hand.RemoveAt(index);
            discardPile.Add(card);
            HandChanged?.Invoke();
            return true;
        }

        public void Burn(int index, ResourceManager resources)
        {
            if (resources == null || index < 0 || index >= hand.Count) return;
            TileDataSO card = hand[index];
            hand.RemoveAt(index);
            discardPile.Add(card);
            resources.BurnCard();
            HandChanged?.Invoke();
        }

        private bool Draw()
        {
            if (drawPile.Count == 0 && discardPile.Count > 0)
            {
                drawPile.AddRange(discardPile);
                discardPile.Clear();
                Shuffle(drawPile);
            }
            if (drawPile.Count == 0) return false;
            hand.Add(drawPile[0]);
            drawPile.RemoveAt(0);
            HandChanged?.Invoke();
            return true;
        }

        private static void Shuffle(List<TileDataSO> cards)
        {
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (cards[i], cards[j]) = (cards[j], cards[i]);
            }
        }
    }
}
