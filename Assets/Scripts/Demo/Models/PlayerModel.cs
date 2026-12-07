using GameFrame.MVC;
using UnityEngine;

namespace GameFrame.Demo
{
    /// <summary>
    /// 玩家数据模型（Model 层）：只保存状态并通过只读 BindableProperty 暴露给 View。
    /// </summary>
    public sealed class PlayerModel : ModelBase
    {
        private readonly BindableProperty<int> _hp = new BindableProperty<int>(100);
        private readonly BindableProperty<int> _maxHp = new BindableProperty<int>(100);
        private readonly BindableProperty<int> _score = new BindableProperty<int>(0);
        private readonly BindableProperty<bool> _isAlive = new BindableProperty<bool>(true);
        private readonly BindableProperty<Vector2> _position = new BindableProperty<Vector2>(Vector2.zero);

        public IReadOnlyBindableProperty<int> Hp => _hp;
        public IReadOnlyBindableProperty<int> MaxHp => _maxHp;
        public IReadOnlyBindableProperty<int> Score => _score;
        public IReadOnlyBindableProperty<bool> IsAlive => _isAlive;
        public IReadOnlyBindableProperty<Vector2> Position => _position;

        public float MoveSpeed { get; set; } = 5f;
        public Vector2 BoundsMin { get; set; } = new Vector2(-8f, -4.5f);
        public Vector2 BoundsMax { get; set; } = new Vector2(8f, 4.5f);

        protected override void OnInit()
        {
            ResetData(100, Vector2.zero);
        }

        protected override void OnDispose()
        {
            _hp.ClearListeners();
            _maxHp.ClearListeners();
            _score.ClearListeners();
            _isAlive.ClearListeners();
            _position.ClearListeners();
        }

        internal void SetHp(int value)
        {
            _hp.Value = value;
            _isAlive.Value = value > 0;
        }

        internal void SetMaxHp(int value)
        {
            _maxHp.Value = value;
        }

        internal void SetScore(int value)
        {
            _score.Value = value;
        }

        internal void SetPosition(Vector2 position)
        {
            _position.Value = position;
        }

        internal void ResetData(int maxHp, Vector2 spawnPosition)
        {
            _maxHp.Value = maxHp;
            _hp.Value = maxHp;
            _score.Value = 0;
            _isAlive.Value = maxHp > 0;
            _position.Value = spawnPosition;
        }
    }
}
