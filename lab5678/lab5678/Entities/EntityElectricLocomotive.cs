using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5678.Entities
{
    /// <summary>
    /// Класс-сущность "Электровоз" (продвинутый объект)
    /// </summary>
    public class EntityElectricLocomotive : EntityLocomotive
    {
        /// <summary>
        /// Дополнительный цвет для опциональных элементов
        /// </summary>
        public Color AdditionalColor { get; init; }

        /// <summary>
        /// Признак наличия пантографа («рогов»)
        /// </summary>
        public bool HasPantograph { get; init; }

        /// <summary>
        /// Признак наличия отсека под электрические батареи
        /// </summary>
        public bool HasBatterySection { get; init; }

        /// <summary>
        /// Конструктор электровоза
        /// </summary>
        public EntityElectricLocomotive(
            int speed, double weight, Color bodyColor, int wheelsPerTruck,
            Color additionalColor, bool hasPantograph, bool hasBatterySection)
            : base(speed, weight, bodyColor, wheelsPerTruck)
        {
            AdditionalColor = additionalColor;
            HasPantograph = hasPantograph;
            HasBatterySection = hasBatterySection;
        }
    }
}
