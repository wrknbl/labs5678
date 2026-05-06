using System;
using System.Drawing;
using lab5678.Entities;

namespace lab5678.Drawings
{
    public class DrawingLocomotive
    {
        protected EntityLocomotive? _entityLocomotive;
        protected int? _startPosX;
        protected int? _startPosY;

        protected int _drawingWidth = 150;
        protected int _drawingHeight = 50;
        protected readonly int _wheelsOffsetDown = 20;

        /// <summary>
        /// Выступ над координатой y (крышей). По умолчанию 0.
        /// </summary>
        public virtual int TopOffset => 0;

        /// <summary>
        /// Полная высота от крыши (y) до нижней точки колёс.
        /// </summary>
        public virtual int TotalDrawingHeight => _drawingHeight + _wheelsOffsetDown;

        public int? PosX => _startPosX;
        public int? PosY => _startPosY;
        public double? LocomotiveStep => _entityLocomotive?.Step;
        public int DrawingWidth => _drawingWidth;
        public int DrawingHeight => _drawingHeight;

        private DrawingLocomotive()
        {
            _startPosX = null;
            _startPosY = null;
        }

        public DrawingLocomotive(int speed, double weight, Color bodyColor, int wheelsPerTruck)
            : this()
        {
            _entityLocomotive = new EntityLocomotive(speed, weight, bodyColor, wheelsPerTruck);
        }

        protected DrawingLocomotive(int width, int height) : this()
        {
            _drawingWidth = width;
            _drawingHeight = height;
        }

        public void SetPosition(int x, int y)
        {
            _startPosX = x;
            _startPosY = y;
        }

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

        public virtual void DrawTransport(Graphics g)
        {
            if (_entityLocomotive == null || !_startPosX.HasValue || !_startPosY.HasValue)
                return;

            int x = _startPosX.Value;
            int y = _startPosY.Value;
            int width = _drawingWidth;
            int height = _drawingHeight;

            using Pen blackPen = new Pen(Color.Black, 2);
            using Brush blackBrush = new SolidBrush(Color.Black);
            using Brush blueBrush = new SolidBrush(Color.LightBlue);
            using Brush bodyBrush = new SolidBrush(_entityLocomotive.BodyColor);

            // Корпус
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

            // Колёса
            int wheelsCount = _entityLocomotive.WheelsPerTruck;
            DrawWheelsForTruck(g, blackPen, blackBrush, x, y, width, height, wheelsCount);
        }

        protected virtual void DrawWheelsForTruck(Graphics g, Pen pen, Brush brush,
            int x, int y, int width, int height, int wheelsCount)
        {
            int frontTruckX = x + 10;
            int truckY = y + height;
            int rearTruckX = x + width - 56;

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