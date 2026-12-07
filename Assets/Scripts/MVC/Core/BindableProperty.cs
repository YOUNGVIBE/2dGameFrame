using System;
using System.Collections.Generic;

namespace GameFrame.MVC
{
    /// <summary>
    /// 只读响应式属性接口。推荐由 Model 暴露给 View 监听，防止 View 直接篡改数据。
    /// </summary>
    public interface IReadOnlyBindableProperty<T>
    {
        T Value { get; }

        /// <summary>
        /// 注册值变更回调（仅在后续值变化时触发）。
        /// </summary>
        IUnregister Register(Action<T> onValueChanged);

        /// <summary>
        /// 注册值变更回调，并立即以当前值触发一次回调（适合 View 初始化同步）。
        /// </summary>
        IUnregister RegisterWithInitValue(Action<T> onValueChanged);

        /// <summary>
        /// 手动取消注册回调。
        /// </summary>
        void Unregister(Action<T> onValueChanged);
    }

    /// <summary>
    /// 可绑定响应式属性，实现 Model 到 View 的单向数据驱动通知。
    /// </summary>
    [Serializable]
    public class BindableProperty<T> : IReadOnlyBindableProperty<T>
    {
        private T _value;
        private Action<T> _onValueChanged;

        public BindableProperty(T defaultValue = default)
        {
            _value = defaultValue;
        }

        public T Value
        {
            get => _value;
            set
            {
                if (EqualityComparer<T>.Default.Equals(_value, value))
                {
                    return;
                }

                _value = value;
                _onValueChanged?.Invoke(_value);
            }
        }

        /// <summary>
        /// 静默更新值，不触发变更事件。
        /// </summary>
        public void SetValueWithoutEvent(T newValue)
        {
            _value = newValue;
        }

        /// <summary>
        /// 强制通知所有监听者当前值。
        /// </summary>
        public void Notify()
        {
            _onValueChanged?.Invoke(_value);
        }

        public IUnregister Register(Action<T> onValueChanged)
        {
            if (onValueChanged == null) return null;

            _onValueChanged += onValueChanged;
            return new CustomUnregister(() => Unregister(onValueChanged));
        }

        public IUnregister RegisterWithInitValue(Action<T> onValueChanged)
        {
            if (onValueChanged == null) return null;

            onValueChanged.Invoke(_value);
            return Register(onValueChanged);
        }

        public void Unregister(Action<T> onValueChanged)
        {
            if (onValueChanged == null) return;
            _onValueChanged -= onValueChanged;
        }

        /// <summary>
        /// 清空所有订阅者。
        /// </summary>
        public void ClearListeners()
        {
            _onValueChanged = null;
        }

        public override string ToString()
        {
            return _value != null ? _value.ToString() : "null";
        }
    }
}
