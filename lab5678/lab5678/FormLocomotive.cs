using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab5678
{
    public partial class FormLocomotive : Form
    {
        public FormLocomotive()
        {
            InitializeComponent();
            _canvas = new CanvasForLocomotive();
            _canvas.SetPictureSize(pictureBoxLocomotive.Width,
            pictureBoxLocomotive.Height);
            _checkBordersState = DirectionType.None;
        }
        private void buttonCreateLocomotive_Click(object sender, EventArgs e)
        {
            Random random = new();
            DrawingLocomotive locomotive = new();
            locomotive.Init(random.Next(100, 300), random.Next(1000, 3000), Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256)), random.Next(2,5));
            if (_canvas.InsertLocomotive(locomotive))
            {
                _canvas.SetLocomotivePosition(random.Next(10, 100), random.Next(10, 100));
                Draw();
            }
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


    }
}
