using UnityEngine;
using UnityEngine.InputSystem;

namespace ChronoLoop.Gameplay
{
    public sealed class GameSpeed : MonoBehaviour
    {
        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
                Time.timeScale = Mathf.Approximately(Time.timeScale, 0f) ? 1f : 0f;
        }

        public void Pause() => Time.timeScale = 0f;
        public void Normal() => Time.timeScale = 1f;
        public void Fast() => Time.timeScale = 2f;

        private void OnDisable() => Time.timeScale = 1f;
    }
}
