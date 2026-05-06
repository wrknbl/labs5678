using System.Collections.Generic;

namespace lab5678.CollectionGenericObjects
{
    /// <summary>
    /// Реализация интерфейса ICollectionGenericObjects на основе List<T>
    /// </summary>
    public class ListGenericObjects<T> : ICollectionGenericObjects<T> where T : class
    {
        private readonly List<T?> _list = new();
        private int _maxCount;

        public int CountObjects => _list.Count;

        public int MaxCount
        {
            set
            {
                if (value > 0)
                    _maxCount = value;
            }
        }

        public T? GetObject(int position)
        {
            if (position < 0 || position >= _list.Count)
                return null;
            return _list[position];
        }

        public bool InsertObject(T obj)
        {
            if (_list.Count >= _maxCount) return false;
            _list.Insert(0, obj);
            return true;
        }

        public bool InsertObject(T obj, int position)
        {
            if (position < 0 || position > _list.Count)
                return false;
            if (_list.Count >= _maxCount)
                return false;
            _list.Insert(position, obj);
            return true;
        }

        public bool RemoveObject(int position)
        {
            if (position < 0 || position >= _list.Count)
                return false;
            _list.RemoveAt(position);
            return true;
        }
    }
}