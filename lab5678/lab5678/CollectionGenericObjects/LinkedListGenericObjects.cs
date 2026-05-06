using System.Collections.Generic;

namespace lab5678.CollectionGenericObjects
{
    /// <summary>
    /// Реализация интерфейса ICollectionGenericObjects на основе LinkedList<T>
    /// </summary>
    public class LinkedListGenericObjects<T> : ICollectionGenericObjects<T> where T : class
    {
        private readonly LinkedList<T> _list = new();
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
            var node = _list.First;
            for (int i = 0; i < position; i++)
                node = node!.Next;
            return node!.Value;
        }

        public bool InsertObject(T obj)
        {
            if (_list.Count >= _maxCount) return false;
            _list.AddFirst(obj);
            return true;
        }

        public bool InsertObject(T obj, int position)
        {
            if (position < 0 || position > _list.Count)
                return false;
            if (_list.Count >= _maxCount)
                return false;

            if (position == 0)
            {
                _list.AddFirst(obj);
                return true;
            }

            var node = _list.First;
            for (int i = 0; i < position - 1; i++)
                node = node!.Next;
            _list.AddAfter(node!, obj);
            return true;
        }

        public bool RemoveObject(int position)
        {
            if (position < 0 || position >= _list.Count)
                return false;
            var node = _list.First;
            for (int i = 0; i < position; i++)
                node = node!.Next;
            _list.Remove(node!);
            return true;
        }
    }
}