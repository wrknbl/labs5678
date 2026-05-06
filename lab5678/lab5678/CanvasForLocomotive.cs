using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using lab5678.Drawings;

namespace lab5678
{
    public class CanvasForLocomotive
    {
        private DrawingLocomotive? _drawingLocomotive;
        private int? _canvasWidth;
        private int? _canvasHeight;

        public DrawingLocomotive? DrawingLocomotive => _drawingLocomotive;
        /// <summary>
        /// Установка размеров полотна (обычно равно размерам PictureBox)
        /// </summary>
        public void SetPictureSize(int width, int height)
        {
            _canvasWidth = width;
            _canvasHeight = height;
        }

        /// <summary>
        /// Вставка объекта локомотива в поле
        /// </summary>
        /// <returns>true, если объект может быть помещён в поле</returns>
        public bool InsertLocomotive(DrawingLocomotive locomotive)
        {
            if (!_canvasWidth.HasValue || !_canvasHeight.HasValue)
                return false;

            if (locomotive.DrawingWidth > _canvasWidth.Value || locomotive.TotalDrawingHeight > _canvasHeight.Value)
                return false;

            _drawingLocomotive = locomotive;
            return true;
        }

        /// <summary>
        /// Установка позиции локомотива с проверкой границ
        /// </summary>
        public void SetLocomotivePosition(int x, int y)
        {
            if (_drawingLocomotive == null || !_canvasWidth.HasValue || !_canvasHeight.HasValue)
                return;

            int width = _drawingLocomotive.DrawingWidth;
            int height = _drawingLocomotive.TotalDrawingHeight; // высота от y вниз
            int topOffset = _drawingLocomotive.TopOffset;

            // Верхняя граница: y - topOffset >= 0  =>  y >= topOffset
            if (y < topOffset) y = topOffset;
            // Левая граница
            if (x < 0) x = 0;
            // Правая граница
            if (x + width > _canvasWidth.Value) x = _canvasWidth.Value - width;
            // Нижняя граница: y + height <= canvasHeight
            if (y + height > _canvasHeight.Value) y = _canvasHeight.Value - height;

            _drawingLocomotive.SetPosition(x, y);
        }

        /// <summary>
        /// Перемещение объекта в заданном направлении с проверкой границ
        /// </summary>
        /// <returns>true, если перемещение выполнено</returns>
        public bool MoveTransport(DirectionType direction)
        {
            if (_drawingLocomotive == null || !_canvasWidth.HasValue || !_canvasHeight.HasValue)
                return false;
            if (!_drawingLocomotive.PosX.HasValue || !_drawingLocomotive.PosY.HasValue || !_drawingLocomotive.LocomotiveStep.HasValue)
                return false;

            int currentX = _drawingLocomotive.PosX.Value;
            int currentY = _drawingLocomotive.PosY.Value;
            int step = (int)_drawingLocomotive.LocomotiveStep.Value;
            int width = _drawingLocomotive.DrawingWidth;
            int height = _drawingLocomotive.TotalDrawingHeight;

            int newX = currentX, newY = currentY;

            switch (direction)
            {
                case DirectionType.Left:
                    newX = currentX - step;
                    if (newX < 0) return false;
                    _drawingLocomotive.MoveLeft();
                    return true;

                case DirectionType.Right:
                    newX = currentX + step;
                    if (newX + width > _canvasWidth.Value) return false;
                    _drawingLocomotive.MoveRight();
                    return true;

                case DirectionType.Up:
                    newY = currentY - step;
                    if (newY < _drawingLocomotive.TopOffset) return false;
                    _drawingLocomotive.MoveUp();
                    return true;

                case DirectionType.Down:
                    newY = currentY + step;
                    if (newY + height > _canvasHeight.Value) return false;
                    _drawingLocomotive.MoveDown();
                    return true;

                default:
                    return false;
            }
        }

        /// <summary>
        /// Создание Bitmap с отрисованным локомотивом
        /// </summary>
        public Bitmap? DrawCanvas()
        {
            if (!_canvasWidth.HasValue || !_canvasHeight.HasValue)
                return null;

            Bitmap bmp = new Bitmap(_canvasWidth.Value, _canvasHeight.Value);
            using Graphics g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            _drawingLocomotive?.DrawTransport(g);
            return bmp;
        }
    }
}
