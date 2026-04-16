using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace lab5678
{
    /// <summary>
    /// Класс-сущность "Локомотив"
    /// </summary>
    public class EntityLocomotive
    {
        /// <summary>
        /// Скорость
        /// </summary>
        public int Speed { get; private set; }

        /// <summary>
        /// Вес
        /// </summary>
        public double Weight { get; private set; }

        /// <summary>
        /// Основной цвет
        /// </summary>
        public Color BodyColor { get; private set; }

        /// <summary>
        /// Количество колёс в одной тележке (2, 3 или 4) – для усложнённой части
        /// </summary>
        public int WheelsPerTruck { get; private set; }

        /// <summary>
        /// Шаг перемещения локомотива
        /// </summary>
        public double Step => Speed * 100 / Weight;

        /// <summary>
        /// Инициализация полей объекта-сущности
        /// </summary>
        /// <param name="speed">Скорость</param>
        /// <param name="weight">Вес</param>
        /// <param name="bodyColor">Цвет кузова</param>
        /// <param name="wheelsPerTruck">Кол-во колёс в тележке (2-4)</param>
        public void Init(int speed, double weight, Color bodyColor, int wheelsPerTruck)
        {
            Speed = speed;
            Weight = weight;
            BodyColor = bodyColor;
            WheelsPerTruck = wheelsPerTruck;
        }
    }
}