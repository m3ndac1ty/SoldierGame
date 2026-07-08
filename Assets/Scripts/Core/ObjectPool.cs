using System;
using System.Collections.Generic;
using UnityEngine;

namespace SoldierGame.Core
{
    /// <summary>
    /// Minimal generic pool for pooled components (used for bullets and floating
    /// effects). Avoids per-shot allocations, which matters a lot on mobile.
    /// </summary>
    public class ObjectPool<T> where T : Component
    {
        private readonly Func<T> _factory;
        private readonly Stack<T> _available = new Stack<T>();
        private readonly Transform _parent;

        public ObjectPool(Func<T> factory, int prewarm = 0, Transform parent = null)
        {
            _factory = factory;
            _parent = parent;
            for (int i = 0; i < prewarm; i++)
            {
                var item = _factory();
                item.gameObject.SetActive(false);
                if (_parent != null) item.transform.SetParent(_parent, false);
                _available.Push(item);
            }
        }

        public T Get()
        {
            T item = _available.Count > 0 ? _available.Pop() : _factory();
            item.gameObject.SetActive(true);
            return item;
        }

        public void Release(T item)
        {
            if (item == null) return;
            item.gameObject.SetActive(false);
            if (_parent != null) item.transform.SetParent(_parent, false);
            _available.Push(item);
        }
    }
}
