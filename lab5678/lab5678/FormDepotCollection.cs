using System;
using System.Drawing;
using System.Windows.Forms;
using lab5678.CollectionGenericObjects;
using lab5678.Companies;
using lab5678.Drawings;

namespace lab5678
{
    public partial class FormDepotCollection : Form
    {
        private AbstractDepot _depot;

        public FormDepotCollection()
        {
            InitializeComponent();
            _depot = new LocomotiveDepot(pictureBoxDepot.Width, pictureBoxDepot.Height,
                new MassiveGenericObjects<DrawingLocomotive>());
        }

        private void ButtonAddLocomotive_Click(object sender, EventArgs e)
        {
            CreateAndAddLocomotive(false);
        }

        private void ButtonAddElectricLocomotive_Click(object sender, EventArgs e)
        {
            CreateAndAddLocomotive(true);
        }

        private void CreateAndAddLocomotive(bool isElectric)
        {
            Random rnd = new Random();
            Color bodyColor = ChooseColor(rnd);

            int speed = rnd.Next(100, 300);
            double weight = rnd.Next(1000, 3000);
            int wheels = rnd.Next(2, 5);
            DrawingLocomotive? locomotive;

            if (!isElectric)
            {
                locomotive = new DrawingLocomotive(speed, weight, bodyColor, wheels);
            }
            else
            {
                Color additionalColor = ChooseColor(rnd);
                bool hasPantograph = rnd.Next(2) == 1;
                bool hasBattery = rnd.Next(2) == 1;
                locomotive = new DrawingElectricLocomotive(speed, weight, bodyColor, wheels,
                    additionalColor, hasPantograph, hasBattery);
            }

            if (locomotive == null) return;

            _depot = _depot + locomotive;
            MessageBox.Show("Объект добавлен");
            pictureBoxDepot.Image = _depot.Show();
        }

        private Color ChooseColor(Random rnd)
        {
            using ColorDialog dialog = new ColorDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
                return dialog.Color;
            return Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
        }

        private void ButtonRemoveLocomotive_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maskedTextBoxPosition.Text))
                return;
            if (MessageBox.Show("Удалить объект?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            if (int.TryParse(maskedTextBoxPosition.Text, out int pos))
            {
                _depot = _depot - pos;
                MessageBox.Show("Объект удалён");
                pictureBoxDepot.Image = _depot.Show();
            }
            else
            {
                MessageBox.Show("Некорректная позиция");
            }
        }

        private void ButtonSendToTest_Click(object sender, EventArgs e)
        {
            DrawingLocomotive? loco = _depot.GetRandomObject();
            if (loco == null)
            {
                MessageBox.Show("Нет объектов для передачи");
                return;
            }
            FormLocomotive testForm = new FormLocomotive();
            testForm.SetDrawingLocomotive(loco);
            testForm.ShowDialog();
        }

        private void ButtonRefresh_Click(object sender, EventArgs e)
        {
            pictureBoxDepot.Image = _depot.Show();
        }

        private void buttonAddLocomotive_MouseCaptureChanged(object sender, EventArgs e)
        {

        }
    }
}