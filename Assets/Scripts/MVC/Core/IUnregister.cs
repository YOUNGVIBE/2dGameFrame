using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameFrame.MVC
{
    /// <summary>
    /// 表示一个可取消的订阅句柄，用于统一管理事件与属性监听的生命周期。
    /// </summary>
    public interface IUnregister
    {
        void Unregister();
    }

    /// <summary>
    /// 基于回调委托的轻量级取消注册实现。
    /// </summary>
    public sealed class CustomUnregister : IUnregister
    {
        private Action _onUnregister;

        public CustomUnregister(Action onUnregister)
        {
            _onUnregister = onUnregister;
        }

        public void Unregister()
        {
            if (_onUnregister == null) return;
            var callback = _onUnregister;
            _onUnregister = null;
            callback.Invoke();
        }
    }

    /// <summary>
    /// 批量管理多个 IUnregister 的容器，适合在 Controller / Model / View 销毁时一次性解绑。
    /// </summary>
    public sealed class UnregisterList : IUnregister
    {
        private readonly List<IUnregister> _items = new List<IUnregister>();

        public int Count => _items.Count;

        public void Add(IUnregister unregister)
        {
            if (unregister != null)
            {
                _items.Add(unregister);
            }
        }

        public void UnregisterAll()
        {
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                _items[i]?.Unregister();
            }
            _items.Clear();
        }

        public void Unregister()
        {
            UnregisterAll();
        }
    }

    /// <summary>
    /// 挂载在 GameObject 上的触发器，在对象销毁时自动释放关联的所有订阅。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UnregisterOnDestroyTrigger : MonoBehaviour
    {
        private readonly UnregisterList _unregisterList = new UnregisterList();

        public void AddUnregister(IUnregister unregister)
        {
            _unregisterList.Add(unregister);
        }

        private void OnDestroy()
        {
            _unregisterList.UnregisterAll();
        }
    }

    /// <summary>
    /// IUnregister 便捷扩展方法。
    /// </summary>
    public static class UnregisterExtensions
    {
        /// <summary>
        /// 绑定到指定 GameObject 的生命周期，GameObject 销毁时自动取消注册。
        /// </summary>
        public static IUnregister UnregisterWhenGameObjectDestroyed(this IUnregister self, GameObject gameObject)
        {
            if (self == null || gameObject == null) return self;

            var trigger = gameObject.GetComponent<UnregisterOnDestroyTrigger>();
            if (trigger == null)
            {
                trigger = gameObject.AddComponent<UnregisterOnDestroyTrigger>();
            }
            trigger.AddUnregister(self);
            return self;
        }

        /// <summary>
        /// 绑定到指定 Component 所属 GameObject 的生命周期。
        /// </summary>
        public static IUnregister UnregisterWhenGameObjectDestroyed(this IUnregister self, Component component)
        {
            if (self == null || component == null) return self;
            return self.UnregisterWhenGameObjectDestroyed(component.gameObject);
        }

        /// <summary>
        /// 添加到指定 UnregisterList 中统一管理。
        /// </summary>
        public static IUnregister AddTo(this IUnregister self, UnregisterList list)
        {
            list?.Add(self);
            return self;
        }
    }
}
