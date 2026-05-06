using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5678.MovementStrategy
{
    public class MoveToCenter : BaseTemplateMovement
    {
        protected override bool IsTargetDestination()
        {
            ObjectCoordinates? obj = GetObjectCoordinates();
            if (obj == null) return false;
            int step = GetStep() ?? 0;
            return Math.Abs(obj.ObjectMiddleHorizontal - FieldWidth / 2) <= step &&
                   Math.Abs(obj.ObjectMiddleVertical - FieldHeight / 2) <= step;
        }

        protected override void MoveToTarget()
        {
            ObjectCoordinates? obj = GetObjectCoordinates();
            if (obj == null) return;
            int step = GetStep() ?? 0;

            int diffX = obj.ObjectMiddleHorizontal - FieldWidth / 2;
            if (Math.Abs(diffX) > step)
            {
                if (diffX > 0) MoveLeft();
                else MoveRight();
            }

            int diffY = obj.ObjectMiddleVertical - FieldHeight / 2;
            if (Math.Abs(diffY) > step)
            {
                if (diffY > 0) MoveUp();
                else MoveDown();
            }
        }
    }
}
