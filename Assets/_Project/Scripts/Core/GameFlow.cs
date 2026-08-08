using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace NeonBreach
{
    public sealed class GameFlow : MonoBehaviour
    {
        private PlayerController _player; private GameHud _hud; private int _remainingEnemies; private bool _active; private bool _ended;
        public void Initialize(PlayerController player, GameHud hud) { _player = player; _hud = hud; _player.Health.Died += _ => Lose(); }
        public void SetRemainingEnemies(int count) { _remainingEnemies = count; UpdateObjective(); }
        public void EnemyDefeated() { _remainingEnemies--; UpdateObjective(); }
        public void ShowMenu() { _active = false; _player.SetControls(false); _hud.ShowOverlay("NEON BREACH\n\nThird-person shooter prototype\n\nPress ENTER to deploy\nWASD - move | Shift - run | Mouse - aim/fire\n1-6 - weapons | R - reload"); }
        private void Update() => HandleState();
        private void HandleState()
        {
            if (Keyboard.current == null) return;
            if (!_active && Keyboard.current.enterKey.wasPressedThisFrame) { if (_ended) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); else Begin(); }
            if (_active && Keyboard.current.escapeKey.wasPressedThisFrame) { _active = false; _player.SetControls(false); _hud.ShowOverlay("PAUSED\n\nPress ENTER to continue"); }
        }
        private void Begin() { _active = true; _hud.HideOverlay(); _player.SetControls(true); Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; UpdateObjective(); }
        private void UpdateObjective() { if (_hud != null) _hud.SetObjective(_remainingEnemies > 0 ? "Objective: eliminate hostiles (" + _remainingEnemies + ")" : "Objective: reach evacuation beacon"); }
        public void TryWin() { if (!_active || _remainingEnemies > 0) return; _active = false; _ended = true; _player.SetControls(false); _hud.ShowOverlay("MISSION COMPLETE\n\nPress ENTER to restart"); }
        private void Lose() { _active = false; _ended = true; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; _hud.ShowOverlay("MISSION FAILED\n\nPress ENTER to restart"); }
    }
}
