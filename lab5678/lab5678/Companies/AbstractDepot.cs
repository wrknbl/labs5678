using System;
using System.Drawing;
using lab5678.CollectionGenericObjects;
using lab5678.Drawings;

namespace lab5678.Companies
{
    /// <summary>
    /// Абстрактное депо (хранилище локомотивов)
    /// </summary>
    public abstract class AbstractDepot
    {
        protected readonly int _placeSizeWidth;
        protected readonly int _placeSizeHeight;
        protected readonly int _pictureWidth;
        protected readonly int _pictureHeight;
        protected ICollectionGenericObjects<DrawingLocomotive> _collection;

        public AbstractDepot(int pictureWidth, int pictureHeight,
            int placeSizeWidth, int placeSizeHeight,
            ICollectionGenericObjects<DrawingLocomotive> collection)
        {
            _pictureWidth = pictureWidth;
            _pictureHeight = pictureHeight;
            _placeSizeWidth = placeSizeWidth;
            _placeSizeHeight = placeSizeHeight;
            _collection = collection;
            _collection.MaxCount = CalcMaxCount();
        }

        // Перегрузка оператора сложения – добавляет локомотив в коллекцию
        public static AbstractDepot operator +(AbstractDepot depot, DrawingLocomotive locomotive)
        {
            depot._collection.InsertObject(locomotive);
            return depot;
        }

        // Перегрузка оператора вычитания – удаляет локомотив по позиции
        public static AbstractDepot operator -(AbstractDepot depot, int position)
        {
            depot._collection.RemoveObject(position);
            return depot;
        }

        public DrawingLocomotive? GetRandomObject()
        {
            Random rnd = new Random();
            int max = CalcMaxCount();
            DrawingLocomotive? result = null;
            int attempts = 10;
            while (result == null && attempts-- > 0)
                result = _collection.GetObject(rnd.Next(0, max));
            return result;
        }

        public Bitmap? Show()
        {
            Bitmap bitmap = new Bitmap(_pictureWidth, _pictureHeight);
            Graphics g = Graphics.FromImage(bitmap);
            DrawBackground(g);
            DrawObjects(g);
            return bitmap;
        }

        protected abstract void DrawBackground(Graphics g);
        protected abstract void DrawObjects(Graphics g);

        private int CalcMaxCount()
        {
            int cols = _pictureWidth / _placeSizeWidth;
            int rows = _pictureHeight / _placeSizeHeight;
            return cols * rows;
        }
    }
}