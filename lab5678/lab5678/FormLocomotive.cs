using lab5678.Drawings;
using lab5678.MovementStrategy;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using System.Windows.Forms;

namespace lab5678
{
    public partial class FormLocomotive : Form
    {
        private BaseTemplateMovement? _templateMovement;
        public FormLocomotive()
        {
            InitializeComponent();
            _canvas = new CanvasForLocomotive();
            _canvas.SetPictureSize(pictureBoxLocomotive.Width, pictureBoxLocomotive.Height);
            _checkBordersState = DirectionType.None;
        }
        private void CreateLocomotive(bool isElectric)
        {
            Random rnd = new Random();
            DrawingLocomotive? locomotive = null;

            int speed = rnd.Next(100, 300);
            double weight = rnd.Next(1000, 3000);
            Color bodyColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
            int wheels = rnd.Next(2, 5);

            if (!isElectric)
            {
                locomotive = new DrawingLocomotive(speed, weight, bodyColor, wheels);
            }
            else
            {
                Color additionalColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
                bool pantograph = rnd.Next(2) == 1;
                bool battery = rnd.Next(2) == 1;
                locomotive = new DrawingElectricLocomotive(speed, weight, bodyColor, wheels,
                    additionalColor, pantograph, battery);
            }

            if (_canvas.InsertLocomotive(locomotive))
            {
                _canvas.SetLocomotivePosition(rnd.Next(10, 100), rnd.Next(10, 100));
                comboBoxTarget.Enabled = true;
                comboBoxTarget.SelectedIndex = -1;
                buttonStep.Enabled = false;
                Draw();
            }
        }
        private void buttonCreateLocomotive_Click(object sender, EventArgs e)
        {
            CreateLocomotive(false);
        }
        /// <summary> 
        /// Проверка, что объект не выходит за границы при неверно заданных координатах
        /// </summary> 
        /// <param name="sender"></param> 
        /// <param name="e"></param> 
        private void buttonCheckBorders_Click(object sender, EventArgs e)
        {
            Random random = new();
            switch (_checkBordersState)
            {
                case DirectionType.None:
                case DirectionType.Down:
                    _canvas.SetLocomotivePosition(random.Next(10, 100) - 1000, random.Next(10, 100));
                    _checkBordersState = DirectionType.Left;
                    break;
                case DirectionType.Left:
                    _canvas.SetLocomotivePosition(random.Next(10, 100), random.Next(10, 100) - 1000);
                    _checkBordersState = DirectionType.Up;
                    break;
                case DirectionType.Up:
                    _canvas.SetLocomotivePosition(random.Next(10, 100) + pictureBoxLocomotive.Width, random.Next(10, 100));
                    _checkBordersState = DirectionType.Right;
                    break;
                case DirectionType.Right:
                    _canvas.SetLocomotivePosition(random.Next(10, 100), random.Next(10, 100) + pictureBoxLocomotive.Height);
                    _checkBordersState = DirectionType.Down;
                    break;
            }
            Draw();
        }
        private void buttonUp_Click(object sender, EventArgs e)
        {

        }
        private void buttonLeft_Click(object sender, EventArgs e)
        {

        }
        private void buttonDown_Click(object sender, EventArgs e)
        {

        }
        private void buttonRight_Click(object sender, EventArgs e)
        {

        }

        /// <summary> 
        /// Перемещение объекта по форме (нажатие кнопок навигации) 
        /// </summary> 
        /// <param name="sender"></param> 
        /// <param name="e"></param> 
        private void buttonMove_Click(object sender, EventArgs e)
        {
            string name = ((Button)sender)?.Name ?? string.Empty;
            DirectionType direction = DirectionType.None;
            switch (name)
            {
                case "buttonUp":
                    direction = DirectionType.Up;
                    break;
                case "buttonDown":
                    direction = DirectionType.Down;
                    break;
                case "buttonLeft":
                    direction = DirectionType.Left;
                    break;
                case "buttonRight":
                    direction = DirectionType.Right;
                    break;
            }

            if (_canvas.MoveTransport(direction))
            {
                Draw();
            }
        }

        /// <summary> 
        /// Поле-объект полотно 
        /// </summary> 
        private readonly CanvasForLocomotive _canvas;

        /// <summary> 
        /// Поле для фиксации состояния для следующего шага проверки выхода за границы
        /// </summary> 
        private DirectionType _checkBordersState;

        /// <summary> 
        /// Метод прорисовки машины 
        /// </summary> 
        private void Draw() => pictureBoxLocomotive.Image = _canvas.DrawCanvas();

        private void buttonCreateElectric_Click(object sender, EventArgs e)
        {
            CreateLocomotive(true);
        }

        private void comboBoxTarget_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_canvas.DrawingLocomotive == null) return;

            _templateMovement = comboBoxTarget.SelectedIndex switch
            {
                0 => new MoveToCenter(),
                1 => new MoveToRightDownBorder(),
                _ => null
            };

            if (_templateMovement != null)
            {
                var adapter = new MoveableAdapterLocomotive(_canvas.DrawingLocomotive);
                _templateMovement.SetData(adapter, pictureBoxLocomotive.Width, pictureBoxLocomotive.Height);
                comboBoxTarget.Enabled = false;
                buttonStep.Enabled = true;
            }
        }

        private void buttonStep_Click(object sender, EventArgs e)
        {
            if (_templateMovement == null) return;

            _templateMovement.MakeStep();
            if (_templateMovement.IsFinishReached)
            {
                comboBoxTarget.Enabled = true;
                comboBoxTarget.SelectedIndex = -1;
                buttonStep.Enabled = false;
            }
            Draw();
        }
    }
}
