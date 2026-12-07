using UnityEngine;
using ChronoLoop;
using ChronoLoop.Gameplay;
using ChronoLoop.Narrative;

namespace ChronoLoop.Gameplay
{
    /// <summary>Temporary zero-dependency HUD for validating the MVP loop before production UI.</summary>
    public sealed class MVPDebugHUD : MonoBehaviour
    {
        [SerializeField] private TimeLoopManager timeLoop;
        [SerializeField] private ResourceManager resources;
        [SerializeField] private DeckController deck;
        [SerializeField] private BuildController build;
        [SerializeField] private RoadBuilder roads;
        [SerializeField] private CitadelHealth citadel;
        [SerializeField] private WaveDirector waves;
        [SerializeField] private NarrativeManager narrative;
        private string narrativeTitle;
        private string narrativeText;
        private GUIStyle label;
        private GUIStyle panel;

        private void Awake()
        {
            if (timeLoop == null) timeLoop = FindFirstObjectByType<TimeLoopManager>();
            if (resources == null) resources = FindFirstObjectByType<ResourceManager>();
            if (deck == null) deck = FindFirstObjectByType<DeckController>();
            if (build == null) build = FindFirstObjectByType<BuildController>();
            if (roads == null) roads = FindFirstObjectByType<RoadBuilder>();
            if (citadel == null) citadel = FindFirstObjectByType<CitadelHealth>();
            if (waves == null) waves = FindFirstObjectByType<WaveDirector>();
            if (narrative == null) narrative = FindFirstObjectByType<NarrativeManager>();
        }

        private void OnEnable()
        {
            if (narrative != null) narrative.EventTriggered += OnNarrativeEvent;
        }

        private void OnDisable()
        {
            if (narrative != null) narrative.EventTriggered -= OnNarrativeEvent;
        }

        private void OnNarrativeEvent(NarrativeEventDefinition definition)
        {
            if (definition == null) return;
            narrativeTitle = definition.title;
            narrativeText = definition.summary;
        }

        private void OnGUI()
        {
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 15, normal = { textColor = Color.white } };
                panel = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.UpperLeft };
            }

            GUILayout.BeginArea(new Rect(12, 12, 380, 250), GUIContent.none, panel);
            GUILayout.Label("CHRONO-LOOP BASTION  |  MVP", label);
            GUILayout.Label("Loop: " + (timeLoop != null ? timeLoop.CurrentLoopNumber.ToString() : "-") +
                "  Phase: " + (timeLoop != null ? timeLoop.Phase.ToString() : "missing"), label);
            GUILayout.Label("Entropy: " + (timeLoop != null ? timeLoop.CurrentEntropy.ToString() : "-") +
                "  Chronoshards: " + (timeLoop != null && timeLoop.SaveData != null ? timeLoop.SaveData.citadel.chronoshards.ToString() : "-"), label);
            GUILayout.Label("Mana: " + (resources != null && resources.Wallet != null ? resources.Wallet.Mana.ToString() : "-") +
                "  Gold: " + (resources != null && resources.Wallet != null ? resources.Wallet.Gold.ToString() : "-"), label);
            GUILayout.Label("Citadel HP: " + (citadel != null ? citadel.HP + "/" + citadel.MaxHP : "-") +
                "  Wave: " + (waves != null ? waves.CurrentWave.ToString() : "-"), label);
            GUILayout.Label("Road: " + (roads != null ? roads.Path.Count + " cells / " + (roads.IsComplete ? "complete" : "building") : "missing"), label);
            GUILayout.Label("Build mode: " + (build != null ? (build.CardMode ? "CARD " + (build.SelectedCardIndex + 1) : build.Mode.ToString()) : "-"), label);
            GUILayout.Label("R: next loop after run | Space: pause", label);
            if (deck != null)
            {
                for (int i = 0; i < deck.Hand.Count; i++)
                {
                    var card = deck.Hand[i];
                    GUILayout.Label((i + 1) + ". " + (card != null ? card.displayName + " [" + card.type + ", " + card.manaCost + " mana]" : "Empty"), label);
                }
            }
            GUILayout.EndArea();

            if (!string.IsNullOrEmpty(narrativeText))
            {
                GUILayout.BeginArea(new Rect(12, Screen.height - 150, Mathf.Min(620, Screen.width - 24), 138), GUIContent.none, panel);
                GUILayout.Label(narrativeTitle, label);
                GUILayout.Label(narrativeText, label);
                if (GUILayout.Button("Continue")) { narrativeTitle = null; narrativeText = null; }
                GUILayout.EndArea();
            }
        }
    }
}
