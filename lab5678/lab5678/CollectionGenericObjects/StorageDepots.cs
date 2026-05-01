using System.Collections.Generic;
using System.Linq;
using lab5678.Companies;
using lab5678.Drawings;

namespace lab5678.CollectionGenericObjects
{
    /// <summary>
    /// Хранилище компаний (депо) с доступом по имени
    /// </summary>
    public class StorageDepots
    {
        private readonly Dictionary<string, AbstractDepot> _depots = new();

        /// <summary>
        /// Список ключей (имён депо)
        /// </summary>
        public List<string> StorageKeys => _depots.Keys.ToList();

        /// <summary>
        /// Добавить депо в хранилище
        /// </summary>
        public void AddDepot(string name, CollectionType collectionType, int pictureWidth, int pictureHeight)
        {
            // Генерируем полное имя с указанием типа коллекции
            string fullName = $"{name} ({collectionType})";
            if (_depots.ContainsKey(fullName))
                return; 

            ICollectionGenericObjects<DrawingLocomotive> collection;
            switch (collectionType)
            {
                case CollectionType.Massive:
                    collection = new MassiveGenericObjects<DrawingLocomotive>();
                    break;
                case CollectionType.List:
                    collection = new ListGenericObjects<DrawingLocomotive>();
                    break;
                case CollectionType.LinkedList:
                    collection = new LinkedListGenericObjects<DrawingLocomotive>();
                    break;
                default:
                    return;
            }

            AbstractDepot depot = new LocomotiveDepot(pictureWidth, pictureHeight, collection);
            _depots.Add(fullName, depot);
        }

        /// <summary>
        /// Удалить депо по имени
        /// </summary>
        public void DelDepot(string name)
        {
            if (string.IsNullOrEmpty(name)) return;
            _depots.Remove(name);
        }

        /// <summary>
        /// Индексатор для доступа к депо по имени
        /// </summary>
        public AbstractDepot? this[string name]
        {
            get
            {
                if (string.IsNullOrEmpty(name)) return null;
                _depots.TryGetValue(name, out var depot);
                return depot;
            }
        }
    }
}