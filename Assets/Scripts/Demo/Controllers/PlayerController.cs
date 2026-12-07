using GameFrame.MVC;
using UnityEngine;

namespace GameFrame.Demo
{
    /// <summary>
    /// 玩家控制器（Controller 层）：集中处理移动边界、扣血/死亡判定、治疗、积分与受击无敌帧等业务规则。
    /// </summary>
    public sealed class PlayerController : ControllerBase, ITickable
    {
        private PlayerModel _playerModel;
        private float _invulnerableTimer;

        public float InvulnerableDuration { get; set; } = 0f;
        public bool IsInvulnerable => _invulnerableTimer > 0f;

        protected override void OnInit()
        {
            _playerModel = GetModel<PlayerModel>();
            _invulnerableTimer = 0f;
        }

        public void Tick(float deltaTime)
        {
            if (_invulnerableTimer > 0f)
            {
                _invulnerableTimer = Mathf.Max(0f, _invulnerableTimer - deltaTime);
            }
        }

        public void Move(Vector2 direction, float deltaTime)
        {
            if (!_playerModel.IsAlive.Value) return;
            if (direction.sqrMagnitude <= Mathf.Epsilon || deltaTime <= 0f) return;

            var normalized = direction.sqrMagnitude > 1f ? direction.normalized : direction;
            var nextPos = _playerModel.Position.Value + normalized * (_playerModel.MoveSpeed * deltaTime);

            nextPos.x = Mathf.Clamp(nextPos.x, _playerModel.BoundsMin.x, _playerModel.BoundsMax.x);
            nextPos.y = Mathf.Clamp(nextPos.y, _playerModel.BoundsMin.y, _playerModel.BoundsMax.y);

            _playerModel.SetPosition(nextPos);
        }

        public void TakeDamage(int damage)
        {
            if (damage <= 0 || !_playerModel.IsAlive.Value || IsInvulnerable) return;

            int nextHp = Mathf.Max(0, _playerModel.Hp.Value - damage);
            _playerModel.SetHp(nextHp);

            if (InvulnerableDuration > 0f)
            {
                _invulnerableTimer = InvulnerableDuration;
            }

            PublishEvent(new PlayerDamagedEvent(damage, nextHp));

            if (nextHp == 0)
            {
                PublishEvent<PlayerDiedEvent>();
            }
        }

        public void Heal(int amount)
        {
            if (amount <= 0 || !_playerModel.IsAlive.Value) return;

            int currentHp = _playerModel.Hp.Value;
            int maxHp = _playerModel.MaxHp.Value;
            int nextHp = Mathf.Min(maxHp, currentHp + amount);
            int actualHealed = nextHp - currentHp;

            if (actualHealed <= 0) return;

            _playerModel.SetHp(nextHp);
            PublishEvent(new PlayerHealedEvent(actualHealed, nextHp));
        }

        public void AddScore(int delta)
        {
            if (delta == 0 || !_playerModel.IsAlive.Value) return;

            int nextScore = Mathf.Max(0, _playerModel.Score.Value + delta);
            _playerModel.SetScore(nextScore);
        }

        public void ResetPlayer()
        {
            _invulnerableTimer = 0f;
            _playerModel.ResetData(_playerModel.MaxHp.Value, Vector2.zero);
            PublishEvent<PlayerResetEvent>();
        }
    }
}
