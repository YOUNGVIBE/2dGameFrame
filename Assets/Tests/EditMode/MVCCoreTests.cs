using System;
using System.Collections.Generic;
using GameFrame.Demo;
using NUnit.Framework;
using UnityEngine;

namespace GameFrame.MVC.Tests
{
    public class MVCCoreTests
    {
        private readonly struct PingEvent
        {
            public int Code { get; }
            public PingEvent(int code) => Code = code;
        }

        private sealed class OrderTrackerModel : ModelBase
        {
            public List<string> Log { get; }
            public OrderTrackerModel(List<string> log) => Log = log;

            protected override void OnInit() => Log.Add("Model.Init");
            protected override void OnDispose() => Log.Add("Model.Dispose");
        }

        private sealed class OrderTrackerController : ControllerBase, ITickable, IFixedTickable
        {
            private readonly List<string> _log;
            public int TickCount { get; private set; }
            public int FixedTickCount { get; private set; }
            public int ReceivedEvents { get; private set; }

            public OrderTrackerController(List<string> log) => _log = log;

            protected override void OnInit()
            {
                // Controller 初始化时应能安全获取已初始化的 Model
                var model = GetModel<OrderTrackerModel>();
                Assert.IsNotNull(model);
                _log.Add("Controller.Init");

                SubscribeEvent<PingEvent>(_ => ReceivedEvents++);
            }

            public void Tick(float deltaTime) => TickCount++;
            public void FixedTick(float fixedDeltaTime) => FixedTickCount++;

            protected override void OnDispose() => _log.Add("Controller.Dispose");
        }

        private sealed class MultiplyCommand : CommandBase<int>
        {
            private readonly int _a;
            private readonly int _b;

            public MultiplyCommand(int a, int b)
            {
                _a = a;
                _b = b;
            }

            protected override int OnExecute() => _a * _b;
        }

        [Test]
        public void BindableProperty_NotifiesOnlyOnChange_AndSupportsUnregister()
        {
            var prop = new BindableProperty<int>(10);
            var history = new List<int>();

            var handle = prop.RegisterWithInitValue(v => history.Add(v));
            Assert.AreEqual(new[] { 10 }, history);

            // 相同值不重复触发
            prop.Value = 10;
            Assert.AreEqual(1, history.Count);

            // 值变化触发
            prop.Value = 25;
            Assert.AreEqual(new[] { 10, 25 }, history);

            // 静默赋值不触发
            prop.SetValueWithoutEvent(30);
            Assert.AreEqual(30, prop.Value);
            Assert.AreEqual(2, history.Count);

            // 解绑后不再触发
            handle.Unregister();
            prop.Value = 99;
            Assert.AreEqual(2, history.Count);
        }

        [Test]
        public void EventBus_SafeUnsubscribeDuringPublish()
        {
            var bus = new EventBus();
            int firstCount = 0;
            int secondCount = 0;
            IUnregister firstHandle = null;

            firstHandle = bus.Subscribe<PingEvent>(_ =>
            {
                firstCount++;
                firstHandle.Unregister();
            });
            bus.Subscribe<PingEvent>(_ => secondCount++);

            bus.Publish(new PingEvent(1));
            bus.Publish(new PingEvent(2));

            Assert.AreEqual(1, firstCount);
            Assert.AreEqual(2, secondCount);
        }

        [Test]
        public void MVCContext_LifecycleOrder_Ticking_AndAutoCleanup()
        {
            var log = new List<string>();
            var context = new MVCContext();
            var model = new OrderTrackerModel(log);
            var controller = new OrderTrackerController(log);

            context.RegisterModel(model);
            context.RegisterController(controller);
            context.Initialize();

            Assert.AreEqual(new[] { "Model.Init", "Controller.Init" }, log);

            context.Tick(0.016f);
            context.FixedTick(0.02f);
            Assert.AreEqual(1, controller.TickCount);
            Assert.AreEqual(1, controller.FixedTickCount);

            context.EventBus.Publish(new PingEvent(42));
            Assert.AreEqual(1, controller.ReceivedEvents);

            int product = context.SendCommand(new MultiplyCommand(6, 7));
            Assert.AreEqual(42, product);

            context.Dispose();
            Assert.AreEqual(new[] { "Model.Init", "Controller.Init", "Controller.Dispose", "Model.Dispose" }, log);

            // Dispose 后事件已清理，不再触发
            context.EventBus.Publish(new PingEvent(99));
            Assert.AreEqual(1, controller.ReceivedEvents);
        }

        [Test]
        public void MVCContext_DuplicateModelRegistration_Throws()
        {
            using var context = new MVCContext();
            context.RegisterModel(new PlayerModel());

            Assert.Throws<InvalidOperationException>(() => context.RegisterModel(new PlayerModel()));
        }

        [Test]
        public void Demo_PlayerFlow_Commands_Events_AndBoundsClamp()
        {
            using var context = new MVCContext();
            var model = new PlayerModel();
            var controller = new PlayerController { InvulnerableDuration = 0.5f };

            context.RegisterModel(model);
            context.RegisterController(controller);
            context.Initialize();

            int damagedEvents = 0;
            int healedEvents = 0;
            int diedEvents = 0;
            int resetEvents = 0;

            context.EventBus.Subscribe<PlayerDamagedEvent>(_ => damagedEvents++);
            context.EventBus.Subscribe<PlayerHealedEvent>(_ => healedEvents++);
            context.EventBus.Subscribe<PlayerDiedEvent>(_ => diedEvents++);
            context.EventBus.Subscribe<PlayerResetEvent>(_ => resetEvents++);

            // 1. 移动与边界钳制
            context.SendCommand(new MovePlayerCommand(Vector2.right, 10f));
            Assert.AreEqual(model.BoundsMax.x, model.Position.Value.x, 0.0001f);

            // 2. 扣血与无敌帧验证
            context.SendCommand(new DamagePlayerCommand(30));
            Assert.AreEqual(70, model.Hp.Value);
            Assert.AreEqual(1, damagedEvents);

            // 无敌期间再次扣血被忽略
            context.SendCommand(new DamagePlayerCommand(30));
            Assert.AreEqual(70, model.Hp.Value);

            // 经过无敌时间后可再次受伤
            context.Tick(0.6f);
            context.SendCommand(new HealPlayerCommand(50));
            Assert.AreEqual(100, model.Hp.Value);
            Assert.AreEqual(1, healedEvents);

            // 3. 加分与致命伤害
            context.SendCommand(new AddScoreCommand(25));
            Assert.AreEqual(25, model.Score.Value);

            context.SendCommand(new DamagePlayerCommand(120));
            Assert.AreEqual(0, model.Hp.Value);
            Assert.IsFalse(model.IsAlive.Value);
            Assert.AreEqual(1, diedEvents);

            // 死亡后无法移动或加分
            var posAtDeath = model.Position.Value;
            context.SendCommand(new MovePlayerCommand(Vector2.left, 1f));
            context.SendCommand(new AddScoreCommand(50));
            Assert.AreEqual(posAtDeath, model.Position.Value);
            Assert.AreEqual(25, model.Score.Value);

            // 4. 重置角色
            context.SendCommand<ResetPlayerCommand>();
            Assert.AreEqual(100, model.Hp.Value);
            Assert.AreEqual(0, model.Score.Value);
            Assert.IsTrue(model.IsAlive.Value);
            Assert.AreEqual(Vector2.zero, model.Position.Value);
            Assert.AreEqual(1, resetEvents);
        }
    }
}
