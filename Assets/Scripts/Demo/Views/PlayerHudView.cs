using GameFrame.MVC;
using UnityEngine;

namespace GameFrame.Demo
{
    /// <summary>
    /// 玩家 HUD 视图（View 层）：订阅 PlayerModel 数据并渲染交互面板，无需额外配置 Canvas 即可直接体验。
    /// </summary>
    public sealed class PlayerHudView : ViewBase
    {
        private int _hp;
        private int _maxHp;
        private int _score;
        private bool _isAlive;
        private Vector2 _position;
        private string _lastEventMessage = "Ready";

        protected override void OnBind()
        {
            var playerModel = GetModel<PlayerModel>();

            BindProperty(playerModel.Hp, hp => _hp = hp, invokeImmediately: true);
            BindProperty(playerModel.MaxHp, maxHp => _maxHp = maxHp, invokeImmediately: true);
            BindProperty(playerModel.Score, score => _score = score, invokeImmediately: true);
            BindProperty(playerModel.IsAlive, alive => _isAlive = alive, invokeImmediately: true);
            BindProperty(playerModel.Position, pos => _position = pos, invokeImmediately: true);

            SubscribeEvent<PlayerDamagedEvent>(e => _lastEventMessage = $"Damaged -{e.Damage} (HP: {e.RemainingHp})");
            SubscribeEvent<PlayerHealedEvent>(e => _lastEventMessage = $"Healed +{e.Amount} (HP: {e.CurrentHp})");
            SubscribeEvent<PlayerDiedEvent>(_ => _lastEventMessage = "Player Died!");
            SubscribeEvent<PlayerResetEvent>(_ => _lastEventMessage = "Player Reset");
        }

        private void OnGUI()
        {
            if (!IsBound) return;

            GUILayout.BeginArea(new Rect(16, 16, 300, 250), "2D MVC Demo HUD", GUI.skin.window);
            GUILayout.Space(6);

            GUILayout.Label($"Status: {(_isAlive ? "Alive" : "Dead")}");
            GUILayout.Label($"HP: {_hp} / {_maxHp}");
            GUILayout.Label($"Score: {_score}");
            GUILayout.Label($"Position: ({_position.x:F2}, {_position.y:F2})");
            GUILayout.Label($"Event: {_lastEventMessage}");

            GUILayout.Space(8);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Damage -20 (J)"))
            {
                SendCommand(new DamagePlayerCommand(20));
            }
            if (GUILayout.Button("Heal +15 (K)"))
            {
                SendCommand(new HealPlayerCommand(15));
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Score +10 (Space)"))
            {
                SendCommand(new AddScoreCommand(10));
            }
            if (GUILayout.Button("Reset (R)"))
            {
                SendCommand<ResetPlayerCommand>();
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(4);
            GUILayout.Label("Move: WASD / Arrow Keys");
            GUILayout.EndArea();
        }
    }
}
