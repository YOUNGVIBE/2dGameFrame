using GameFrame.MVC;
using UnityEngine;

namespace GameFrame.Demo
{
    public sealed class MovePlayerCommand : CommandBase
    {
        private readonly Vector2 _direction;
        private readonly float _deltaTime;

        public MovePlayerCommand(Vector2 direction, float deltaTime)
        {
            _direction = direction;
            _deltaTime = deltaTime;
        }

        protected override void OnExecute()
        {
            GetController<PlayerController>().Move(_direction, _deltaTime);
        }
    }

    public sealed class DamagePlayerCommand : CommandBase
    {
        private readonly int _damage;

        public DamagePlayerCommand(int damage)
        {
            _damage = damage;
        }

        protected override void OnExecute()
        {
            GetController<PlayerController>().TakeDamage(_damage);
        }
    }

    public sealed class HealPlayerCommand : CommandBase
    {
        private readonly int _amount;

        public HealPlayerCommand(int amount)
        {
            _amount = amount;
        }

        protected override void OnExecute()
        {
            GetController<PlayerController>().Heal(_amount);
        }
    }

    public sealed class AddScoreCommand : CommandBase
    {
        private readonly int _delta;

        public AddScoreCommand(int delta)
        {
            _delta = delta;
        }

        protected override void OnExecute()
        {
            GetController<PlayerController>().AddScore(_delta);
        }
    }

    public sealed class ResetPlayerCommand : CommandBase
    {
        protected override void OnExecute()
        {
            GetController<PlayerController>().ResetPlayer();
        }
    }
}
