using System;

namespace lab5678.CollectionGenericObjects
{
    public class MassiveGenericObjects<T> : ICollectionGenericObjects<T> where T : class
    {
        private T?[] _collection = Array.Empty<T?>();

        public int CountObjects
        {
            get
            {
                int count = 0;
                foreach (var item in _collection)
                    if (item != null) count++;
                return count;
            }
        }

        public int MaxCount
        {
            set
            {
                if (value > 0)
                    Array.Resize(ref _collection, value);
            }
        }

        public T? GetObject(int position)
        {
            if (position < 0 || position >= _collection.Length)
                return null;
            return _collection[position];
        }

        public bool InsertObject(T obj)
        {
            return InsertObject(obj, 0);
        }

        public bool InsertObject(T obj, int position)
        {
            if (position < 0 || position >= _collection.Length)
                return false;

            if (_collection[position] == null)
            {
                _collection[position] = obj;
                return true;
            }

            // ищем справа
            for (int i = position + 1; i < _collection.Length; i++)
            {
                if (_collection[i] == null)
                {
                    _collection[i] = obj;
                    return true;
                }
            }
            // ищем слева
            for (int i = position - 1; i >= 0; i--)
            {
                if (_collection[i] == null)
                {
                    _collection[i] = obj;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveObject(int position)
        {
            if (position < 0 || position >= _collection.Length)
                return false;
            if (_collection[position] == null)
                return false;
            _collection[position] = null;
            return true;
        }
    }
}