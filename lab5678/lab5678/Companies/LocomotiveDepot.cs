using System;
using System.Drawing;
using lab5678.CollectionGenericObjects;
using lab5678.Drawings;

namespace lab5678.Companies
{
    /// <summary>
    /// Конкретное депо: заполнение вправо, вверх
    /// </summary>
    public class LocomotiveDepot : AbstractDepot
    {
        public LocomotiveDepot(int pictureWidth, int pictureHeight,
            ICollectionGenericObjects<DrawingLocomotive> collection)
            : base(pictureWidth, pictureHeight, 160, 100, collection)
        { }

        protected override void DrawBackground(Graphics g)
        {
            using Pen pen = new Pen(Color.Gray, 1);
            int cols = (_pictureWidth - 100) / _placeSizeWidth;
            int rows = _pictureHeight / _placeSizeHeight;

            for (int i = 0; i <= cols; i++)
                g.DrawLine(pen, i * _placeSizeWidth, 0, i * _placeSizeWidth, rows * _placeSizeHeight);
            for (int j = 0; j <= rows; j++)
                g.DrawLine(pen, 0, j * _placeSizeHeight, cols * _placeSizeWidth, j * _placeSizeHeight);
        }

        protected override void DrawObjects(Graphics g)
        {
            int cols = (_pictureWidth - 100) / _placeSizeWidth;
            int rows = _pictureHeight / _placeSizeHeight;
            int index = 0;

            // обход снизу вверх, слева направо
            for (int row = rows - 1; row >= 0; row--)
            {
                for (int col = 0; col < cols; col++)
                {
                    DrawingLocomotive? locomotive = _collection.GetObject(index++);
                    if (locomotive != null)
                    {
                        int cellX = col * _placeSizeWidth;
                        int cellY = row * _placeSizeHeight;

                        // Полная высота с учётом верхнего выступа
                        int totalHeight = locomotive.TotalDrawingHeight + locomotive.TopOffset;
                        int offsetX = (_placeSizeWidth - locomotive.DrawingWidth) / 2;
                        int offsetY = (_placeSizeHeight - totalHeight) / 2;

                        // Позиция Y: отступ сверху + выступ над крышей
                        int posY = cellY + offsetY + locomotive.TopOffset;
                        locomotive.SetPosition(cellX + offsetX, posY);
                        locomotive.DrawTransport(g);
                    }
                }
            }
        }
    }
}