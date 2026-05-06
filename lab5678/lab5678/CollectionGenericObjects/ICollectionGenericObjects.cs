namespace lab5678.CollectionGenericObjects
{
    /// <summary>
    /// Параметризованный интерфейс для коллекции объектов
    /// </summary>
    public interface ICollectionGenericObjects<T> where T : class
    {
        int CountObjects { get; }
        int MaxCount { set; }
        T? GetObject(int position);
        bool InsertObject(T obj);
        bool InsertObject(T obj, int position);
        bool RemoveObject(int position);
    }
}