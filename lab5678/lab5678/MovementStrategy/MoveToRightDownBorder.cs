using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5678.MovementStrategy
{
    public class MoveToRightDownBorder : BaseTemplateMovement
    {
        protected override bool IsTargetDestination()
        {
            ObjectCoordinates? obj = GetObjectCoordinates();
            if (obj == null) return false;
            int step = GetStep() ?? 0;
            return (FieldWidth - obj.RightBorder) <= step &&
                   (FieldHeight - obj.DownBorder) <= step;
        }

        protected override void MoveToTarget()
        {
            ObjectCoordinates? obj = GetObjectCoordinates();
            if (obj == null) return;
            int step = GetStep() ?? 0;

            int distToRight = FieldWidth - obj.RightBorder;
            if (distToRight > step)
                MoveRight();
            else if (distToRight < -step)
                MoveLeft();

            int distToBottom = FieldHeight - obj.DownBorder;
            if (distToBottom > step)
                MoveDown();
            else if (distToBottom < -step)
                MoveUp();
        }
    }
}
