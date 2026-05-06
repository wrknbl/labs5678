using System;
using System.Drawing;
using lab5678.Entities;

namespace lab5678.Drawings
{
    public class DrawingElectricLocomotive : DrawingLocomotive
    {
        private const int BatterySectionHeight = 10;  // высота батареи над крышей
        private const int PantographHeight = 20;      // высота пантографа (вверх от крыши)

        public DrawingElectricLocomotive(
            int speed, double weight, Color bodyColor, int wheelsPerTruck,
            Color additionalColor, bool hasPantograph, bool hasBatterySection)
            : base(150, 50)
        {
            _entityLocomotive = new EntityElectricLocomotive(
                speed, weight, bodyColor, wheelsPerTruck,
                additionalColor, hasPantograph, hasBatterySection);
        }

        /// <summary>
        /// Максимальный выступ над координатой y (крышей)
        /// </summary>
        public override int TopOffset
        {
            get
            {
                int offset = 0;
                if (_entityLocomotive is EntityElectricLocomotive electric)
                {
                    if (electric.HasBatterySection)
                        offset = Math.Max(offset, BatterySectionHeight);
                    if (electric.HasPantograph)
                        offset = Math.Max(offset, PantographHeight);
                }
                return offset;
            }
        }

        public override void DrawTransport(Graphics g)
        {
            if (_entityLocomotive is not EntityElectricLocomotive electric)
                return;
            if (!_startPosX.HasValue || !_startPosY.HasValue)
                return;

            int x = _startPosX.Value;
            int y = _startPosY.Value;  // верх корпуса (крыша)
            int width = _drawingWidth;

            base.DrawTransport(g);

            // Доп элементы поверх
            if (electric.HasBatterySection)
                DrawBatterySection(g, x, y, width, electric.AdditionalColor);

            if (electric.HasPantograph)
                DrawPantograph(g, x, y, width, electric.AdditionalColor);
        }

        private void DrawBatterySection(Graphics g, int x, int y, int width, Color color)
        {
            using Brush brush = new SolidBrush(color);
            using Pen pen = new Pen(Color.Black, 2);
            int batteryWidth = 40;
            int batteryX = x + 15;
            int batteryY = y - BatterySectionHeight;
            g.FillRectangle(brush, batteryX, batteryY, batteryWidth, BatterySectionHeight);
            g.DrawRectangle(pen, batteryX, batteryY, batteryWidth, BatterySectionHeight);
        }

        private void DrawPantograph(Graphics g, int x, int y, int width, Color color)
        {
            using Pen pen = new Pen(color, 2);
            Point[] pantographPoints = new Point[]
            {
                new Point(x + width / 2, y),
                new Point(x + width / 2 + 10, y - 10),
                new Point(x + width / 2, y - PantographHeight),
                new Point(x + width / 2 - 10, y - 10),
            };
            g.DrawPolygon(pen, pantographPoints);
        }
    }
}