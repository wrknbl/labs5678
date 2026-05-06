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
        private readonly StorageDepots _storage = new();
        private AbstractDepot? _currentDepot;

        public FormDepotCollection()
        {
            InitializeComponent();
        }

        private void ButtonAddDepot_Click(object sender, EventArgs e)
        {
            string name = textBoxDepotName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите имя депо", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CollectionType colType = CollectionType.Massive;
            if (radioButtonList.Checked) colType = CollectionType.List;
            else if (radioButtonLinkedList.Checked) colType = CollectionType.LinkedList;

            _storage.AddDepot(name, colType, pictureBoxDepot.Width, pictureBoxDepot.Height);
            RefreshListBoxItems();
        }

        private void ButtonDeleteDepot_Click(object sender, EventArgs e)
        {
            if (listBoxDepots.SelectedItem is not string selectedName) return;
            if (MessageBox.Show($"Удалить депо \"{selectedName}\"?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            _storage.DelDepot(selectedName);
            if (_currentDepot == _storage[selectedName])
                _currentDepot = null;

            RefreshListBoxItems();
            pictureBoxDepot.Image = null;
        }

        private void ListBoxDepots_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxDepots.SelectedItem is not string selectedName) return;
            _currentDepot = _storage[selectedName];
            if (_currentDepot != null)
                pictureBoxDepot.Image = _currentDepot.Show();
        }

        private void RefreshListBoxItems()
        {
            listBoxDepots.Items.Clear();
            foreach (var key in _storage.StorageKeys)
                listBoxDepots.Items.Add(key);
        }

        private void ButtonAddLocomotive_Click(object sender, EventArgs e) => CreateAndAddLocomotive(false);
        private void ButtonAddElectricLocomotive_Click(object sender, EventArgs e) => CreateAndAddLocomotive(true);

        private void CreateAndAddLocomotive(bool isElectric)
        {
            if (_currentDepot == null)
            {
                MessageBox.Show("Сначала выберите или создайте депо", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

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
                bool pantograph = rnd.Next(2) == 1;
                bool battery = rnd.Next(2) == 1;
                locomotive = new DrawingElectricLocomotive(speed, weight, bodyColor, wheels,
                    additionalColor, pantograph, battery);
            }

            _currentDepot = _currentDepot + locomotive;
            MessageBox.Show("Объект добавлен");
            pictureBoxDepot.Image = _currentDepot.Show();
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
            if (_currentDepot == null) return;
            if (string.IsNullOrEmpty(maskedTextBoxPosition.Text)) return;
            if (MessageBox.Show("Удалить объект?", "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (int.TryParse(maskedTextBoxPosition.Text, out int pos))
            {
                _currentDepot = _currentDepot - pos;
                MessageBox.Show("Объект удалён");
                pictureBoxDepot.Image = _currentDepot.Show();
            }
            else
            {
                MessageBox.Show("Некорректная позиция");
            }
        }

        private void ButtonSendToTest_Click(object sender, EventArgs e)
        {
            if (_currentDepot == null) return;
            DrawingLocomotive? loco = _currentDepot.GetRandomObject();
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
            if (_currentDepot != null)
                pictureBoxDepot.Image = _currentDepot.Show();
        }

        private void maskedTextBoxPosition_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}