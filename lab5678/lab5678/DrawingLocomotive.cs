using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace lab5678
{
    /// <summary>
    /// Класс, отвечающий за прорисовку и хранение позиции локомотива
    /// </summary>
    public class DrawingLocomotive
    {
        /// <summary>
        /// Ссылка на объект-сущность
        /// </summary>
        private EntityLocomotive? _entityLocomotive;

        /// <summary>
        /// Левая координата прорисовки (X)
        /// </summary>
        private int? _startPosX;

        /// <summary>
        /// Верхняя координата прорисовки (Y)
        /// </summary>
        private int? _startPosY;

        /// <summary>
        /// Ширина области прорисовки (фиксированная, не более 150)
        /// </summary>
        private readonly int _drawingWidth = 150;

        /// <summary>
        /// Высота области прорисовки (фиксированная, не более 150)
        /// </summary>
        private readonly int _drawingHeight = 50;

        // Выступ колёс вниз (подвеска + диаметр)
        private readonly int _wheelsOffsetDown = 20;

        /// <summary>
        /// Реальная высота объекта с учётом колёс (для проверки границ)
        /// </summary>
        public int TotalDrawingHeight => _drawingHeight + _wheelsOffsetDown;

        // Открытые свойства для доступа к закрытым полям
        public int? PosX => _startPosX;
        public int? PosY => _startPosY;
        public double? LocomotiveStep => _entityLocomotive?.Step;
        public int DrawingWidth => _drawingWidth;
        public int DrawingHeight => _drawingHeight;

        /// <summary>
        /// Инициализация прорисовки (создаётся сущность и сбрасываются координаты)
        /// </summary>
        public void Init(int speed, double weight, Color bodyColor, int wheelsPerTruck)
        {
            _entityLocomotive = new EntityLocomotive();
            _entityLocomotive.Init(speed, weight, bodyColor, wheelsPerTruck);
            _startPosX = null;
            _startPosY = null;
        }

        /// <summary>
        /// Установка начальной позиции рисования
        /// </summary>
        public void SetPosition(int x, int y)
        {
            _startPosX = x;
            _startPosY = y;
        }

        // Методы перемещения (изменяют координаты на величину шага)
        public void MoveLeft()
        {
            if (_entityLocomotive == null || !_startPosX.HasValue) return;
            _startPosX -= (int)_entityLocomotive.Step;
        }

        public void MoveRight()
        {
            if (_entityLocomotive == null || !_startPosX.HasValue) return;
            _startPosX += (int)_entityLocomotive.Step;
        }

        public void MoveUp()
        {
            if (_entityLocomotive == null || !_startPosY.HasValue) return;
            _startPosY -= (int)_entityLocomotive.Step;
        }

        public void MoveDown()
        {
            if (_entityLocomotive == null || !_startPosY.HasValue) return;
            _startPosY += (int)_entityLocomotive.Step;
        }

        /// <summary>
        /// Отрисовка локомотива на переданном объекте Graphics
        /// </summary>
        public void DrawTransport(Graphics g)
        {
            if (_entityLocomotive == null || !_startPosX.HasValue || !_startPosY.HasValue)
                return;

            int x = _startPosX.Value;
            int y = _startPosY.Value;
            int width = _drawingWidth;
            int height = _drawingHeight;

            // Перья и кисти
            using Pen blackPen = new Pen(Color.Black, 2);
            using Brush blackBrush = new SolidBrush(Color.Black);
            using Brush blueBrush = new SolidBrush(Color.LightBlue);
            using Brush bodyBrush = new SolidBrush(_entityLocomotive.BodyColor);

            // Корпус локомотива (многоугольник)
            Point[] trainPoints = new Point[]
            {
                new Point(x, y),
                new Point(x, y + height),
                new Point(x + width, y + height),
                new Point(x + width, y + 30),
                new Point(x + width - 20, y),
            };
            g.FillPolygon(bodyBrush, trainPoints);
            g.DrawPolygon(blackPen, trainPoints);

            // Окна
            Point[] windowsPoints1 = new Point[]
            {
                new Point(x + width - 20, y + 10),
                new Point(x + width - 40, y + 10),
                new Point(x + width - 40, y + 25),
                new Point(x + width - 20, y + 25),
            };
            g.FillPolygon(blueBrush, windowsPoints1);
            g.DrawPolygon(blackPen, windowsPoints1);

            Point[] windowsPoints2 = new Point[]
            {
                new Point(x + width - 45, y + 10),
                new Point(x + width - 60, y + 10),
                new Point(x + width - 60, y + 25),
                new Point(x + width - 45, y + 25),
            };
            g.FillPolygon(blueBrush, windowsPoints2);
            g.DrawPolygon(blackPen, windowsPoints2);

            // Дверь
            Point[] doorPoints = new Point[]
            {
                new Point(x + width - 100, y + 10),
                new Point(x + width - 120, y + 10),
                new Point(x + width - 120, y + height - 10),
                new Point(x + width - 100, y + height - 10),
            };
            g.DrawPolygon(blackPen, doorPoints);

            // Декоративные линии
            Point[] decorPoints1 = new Point[]
            {
                new Point(x + width - 100, y + 30),
                new Point(x + width, y + 30),
            };
            g.DrawPolygon(blackPen, decorPoints1);

            Point[] decorPoints2 = new Point[]
            {
                new Point(x + width - 120, y + 30),
                new Point(x, y + 30),
            };
            g.DrawPolygon(blackPen, decorPoints2);

            // Колёса с учётом количества колёс в тележке
            int wheelsCount = _entityLocomotive.WheelsPerTruck; // 2, 3 или 4
            DrawWheelsForTruck(g, blackPen, blackBrush, x, y, width, height, wheelsCount);
        }

        /// <summary>
        /// Вспомогательный метод для рисования колёс на одной тележке
        /// </summary>
        /// <param name="g">Graphics</param>
        /// <param name="pen">Перо</param>
        /// <param name="brush">Кисть</param>
        /// <param name="startX">Начальная X-координата для левого колеса тележки</param>
        /// <param name="baseY">Y-координата верха тележки (низ корпуса)</param>
        /// <param name="wheelsCount">Количество колёс</param>
        /// <param name="leftTruck">true – передняя тележка, false – задняя</param>
        //private void DrawWheelsOnTruck(Graphics g, Pen pen, Brush brush, int startX, int baseY, int wheelsCount, bool leftTruck)
        //{
        //    int wheelDiameter = 15;
        //    int spacing = 20; // расстояние между центрами колёс
        //    int totalWidth = (wheelsCount - 1) * spacing;

        //    // Определяем стартовую позицию для центрирования колёс относительно корпуса
        //    int offsetX;
        //    if (leftTruck)
        //    {
        //        offsetX = startX;
        //    }
        //    else
        //    {
        //        offsetX = startX - totalWidth;
        //    }

        //    // Рисуем "треугольники" подвески (как в исходном коде)
        //    Point[] suspensionPoints = new Point[]
        //    {
        //        new Point(offsetX + 8, baseY),
        //        new Point(offsetX + 8 + totalWidth / 2, baseY + 12),
        //        new Point(offsetX + 8 + totalWidth, baseY),
        //    };
        //    g.FillPolygon(brush, suspensionPoints);

        //    // Рисуем круги колёс
        //    for (int i = 0; i < wheelsCount; i++)
        //    {
        //        int centerX = offsetX + 8 + i * spacing;
        //        int wheelX = centerX - wheelDiameter / 2;
        //        int wheelY = baseY + 5;
        //        g.DrawEllipse(pen, wheelX, wheelY, wheelDiameter, wheelDiameter);
        //    }
        //}
        private void DrawWheelsForTruck(Graphics g, Pen pen, Brush brush,
                                        int x, int y, int width, int height,
                                        int wheelsCount)
        {
            // Передняя тележка (левая)
            int frontTruckX = x + 10; // смещение от левого края корпуса
            int truckY = y + height;  // верх тележки (низ корпуса)

            // Задняя тележка (правая)
            int rearTruckX = x + width - 56; // смещение от левого края корпуса

            switch (wheelsCount)
            {
                case 2:
                    DrawTruckWith2Wheels(g, pen, brush, frontTruckX, truckY);
                    DrawTruckWith2Wheels(g, pen, brush, rearTruckX, truckY);
                    break;
                case 3:
                    DrawTruckWith3Wheels(g, pen, brush, frontTruckX, truckY);
                    DrawTruckWith3Wheels(g, pen, brush, rearTruckX, truckY);
                    break;
                case 4:
                    DrawTruckWith4Wheels(g, pen, brush, frontTruckX, truckY);
                    DrawTruckWith4Wheels(g, pen, brush, rearTruckX, truckY);
                    break;
                default: 
                    DrawTruckWith2Wheels(g, pen, brush, frontTruckX, truckY);
                    DrawTruckWith2Wheels(g, pen, brush, rearTruckX, truckY);
                    break;
            }
        }
        private void DrawTruckWith2Wheels(Graphics g, Pen pen, Brush brush, int startX, int baseY)
        {
            Point[] suspension = new Point[]
            {
                new Point(startX + 8, baseY),
                new Point(startX + 20, baseY + 12),
                new Point(startX + 32, baseY),
            };
            g.FillPolygon(brush, suspension);

            g.DrawEllipse(pen, startX + 1, baseY + 5, 15, 15);
            g.DrawEllipse(pen, startX + 23, baseY + 5, 15, 15);
        }
        private void DrawTruckWith3Wheels(Graphics g, Pen pen, Brush brush, int startX, int baseY)
        {
            Point[] suspension = new Point[]
            {
                new Point(startX + 0, baseY),
                new Point(startX + 20, baseY + 12),
                new Point(startX + 40, baseY),
            };
            g.FillPolygon(brush, suspension);

            g.DrawEllipse(pen, startX - 6, baseY + 5, 15, 15);
            g.DrawEllipse(pen, startX + 13, baseY + 5, 15, 15);
            g.DrawEllipse(pen, startX + 32, baseY + 5, 15, 15);
        }
        private void DrawTruckWith4Wheels(Graphics g, Pen pen, Brush brush, int startX, int baseY)
        {
            Point[] suspension = new Point[]
            {
                new Point(startX - 5, baseY),
                new Point(startX + 22, baseY + 12),
                new Point(startX + 49, baseY),
            };
            g.FillPolygon(brush, suspension);

            g.DrawEllipse(pen, startX - 10, baseY + 5, 15, 15);
            g.DrawEllipse(pen, startX + 7, baseY + 5, 15, 15);
            g.DrawEllipse(pen, startX + 24, baseY + 5, 15, 15);
            g.DrawEllipse(pen, startX + 41, baseY + 5, 15, 15);
        }
    }
}